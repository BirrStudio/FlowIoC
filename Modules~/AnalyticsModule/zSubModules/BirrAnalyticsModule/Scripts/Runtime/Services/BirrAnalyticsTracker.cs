using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using FlowIoC.ConsoleModule;
using Modules.AnalyticsModule.BirrAnalyticsModule.Data.ValueObjects;
using Modules.AnalyticsModule.BirrAnalyticsModule.Enums;
using Modules.AnalyticsModule.Data.ValueObjects;
using Modules.AnalyticsModule.Enums;
using UnityEngine;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>
    /// The contract (Birr Projects docs/analytics.md, section 1) as one engine: the install's
    /// identity, the sessions, the consent mode and its switches, the offline queue, the batches,
    /// the server's detail level and the retries. It owns no Unity callback - the provider tells it
    /// when the app starts, pauses and comes back - and reaches the device only through the four
    /// interfaces it is given, so a test drives it with a hand-set clock and a hand-answered POST.
    /// </summary>
    public class BirrAnalyticsTracker
    {
        public const string STATE_FILE = "state.json";
        public const string QUEUE_FILE = "queue.json";
        public const string INGEST_PATH = "/api/ingest";
        public const string DELETE_PATH = "/api/ingest/delete";
        private const int SCHEMA = 2;

        private readonly BirrAnalyticsSettingsCVO _settings;
        private readonly IBirrClock _clock;
        private readonly IBirrStorage _storage;
        private readonly IBirrTransport _transport;
        private readonly IBirrDevice _device;
        private readonly BirrEventRules _rules = new();
        private readonly BirrConsentResolver _resolver = new();
        private readonly BirrSampler _sampler = new();
        private readonly BirrJsonWriter _writer;
        private readonly HashSet<string> _reportedNames = new();

        private BirrStateSVO _state = new();
        private BirrQueueSVO _queue = new();
        private BirrAnalyticsMode _mode = BirrAnalyticsMode.Aggregate;
        private bool _started;
        private bool _sending;
        private int _requestLimit;

        public BirrAnalyticsTracker(BirrAnalyticsSettingsCVO settings, IBirrClock clock, IBirrStorage storage, IBirrTransport transport,
            IBirrDevice device)
        {
            _settings = settings;
            _clock = clock;
            _storage = storage;
            _transport = transport;
            _device = device;
            _writer = new BirrJsonWriter(settings.StringValueLength);
            _requestLimit = settings.MaxEventsPerRequest;
        }

        public BirrAnalyticsMode Mode => _mode;

        /// <summary>The pseudonymous id; empty in Aggregate mode.</summary>
        public string InstallId => _state.InstallId;

        public string InstallDate => _state.InstallDate;

        public int Detail => _state.Detail;

        public double Sample => _state.Sample;

        public long Session => _state.SessionNumber;

        public bool IsSending => _sending;

        public IReadOnlyList<BirrQueuedEventSVO> Queue => _queue.Events;

        /// <summary>
        /// The app has started: the remembered state and queue are read, the last session closed or
        /// resumed, and the consent mode settled (first_open on a new identity). A session closed
        /// here is a session end, so the queue is sent.
        /// </summary>
        public void Start()
        {
            Load();
            _started = true;

            // The last session closes in the mode it ran in; the mode is settled after, so a new
            // identity's first_open comes before the session it opens, and a withdrawal strips
            // the closed session's summary like every other queued event.
            long now = _clock.NowMs;
            bool ended = false;

            if (_state.SessionOpen)
            {
                bool backgrounded = _state.BackgroundSinceMs > 0;

                if (backgrounded && now - _state.BackgroundSinceMs <= GraceMs)
                {
                    _state.ForegroundSinceMs = now;
                    _state.BackgroundSinceMs = 0;
                }
                else
                {
                    EndSession(backgrounded ? _state.BackgroundSinceMs : _state.LastActiveMs);
                    ended = true;
                }
            }

            if (!_state.SessionOpen)
                StartSession(now);

            ApplyMode(ResolveMode());
            SaveState();

            if (ended || _state.PendingDeletions.Count > 0)
                Flush();
        }

        /// <summary>
        /// One event the game logged. Names outside the contract, the three the plug writes itself,
        /// and a custom event that breaks the server's rules are skipped with one line each; the rest
        /// are queued in the current mode. A level_start without session_index gets the plug's count.
        /// A full-screen ad opening sends the queue at once, like a pause: the app may not come back.
        /// </summary>
        public void Log(AnalyticsEventVO analyticsEvent)
        {
            if (!_started)
                return;

            string name = analyticsEvent.Name;

            if (!_rules.IsKnown(name))
            {
                ReportOnce(name, $"Log - '{name}' is not in the Birr Projects event list and has no c_ prefix; not sent there.");
                return;
            }

            if (_rules.IsWrittenByPlug(name))
            {
                ReportOnce(name, $"Log - '{name}' is written by the Birr plug itself; the game's copy is not sent there.");
                return;
            }

            if (_rules.IsCustom(name))
            {
                string problem = _rules.CustomProblem(analyticsEvent);

                if (problem.Length > 0)
                {
                    FlowLogger.LogWarning($"Log - custom event '{name}' is not sent to Birr Projects: {problem}.");
                    return;
                }
            }
            else
            {
                List<string> missing = _rules.MissingParameters(analyticsEvent);

                if (missing.Count > 0)
                    ReportOnce(name + "#required",
                        $"Log - '{name}' lacks {string.Join(", ", missing)}; the server drops it. Fix the Command that logs it.");
            }

            long now = _clock.NowMs;
            _state.LastActiveMs = now;
            Count(analyticsEvent);

            IReadOnlyList<AnalyticsParameterVO> parameters = analyticsEvent.Parameters;

            if (name == BirrEventRules.LEVEL_START && !Has(analyticsEvent, "session_index"))
                parameters = new List<AnalyticsParameterVO>(parameters) {new("session_index", (long) _state.LevelStarts)};

            string p = _writer.WriteParameters(parameters);

            if (_rules.IsCustom(name) && Encoding.UTF8.GetByteCount(p) > BirrEventRules.CUSTOM_JSON_BYTES)
            {
                FlowLogger.LogWarning($"Log - custom event '{name}' is not sent to Birr Projects: its fields pass {BirrEventRules.CUSTOM_JSON_BYTES} bytes.");
                return;
            }

            Enqueue(name, p, now);
            SaveState();

            if (IsFullScreenAd(analyticsEvent))
                Flush(true);
            else if (_queue.Events.Count >= BatchSize)
                Flush();
        }

        /// <summary>The game's Google consent answer, analytics_storage. Kept across launches, and it decides over the TCF keys.</summary>
        public void SetConsent(bool analyticsStorage)
        {
            _state.HasGoogleConsent = true;
            _state.GoogleAnalyticsStorage = analyticsStorage;

            if (!_started)
            {
                SaveState();
                return;
            }

            ApplyMode(ResolveMode());
            SaveState();

            if (_state.PendingDeletions.Count > 0)
                Flush(true);
        }

        /// <summary>
        /// The app went to the background: the foreground time is banked, a provisional session_end
        /// is queued - the session so far, with the level still open in it - and the queue is sent.
        /// A player who never comes back has then already reported the session's end; one who comes
        /// back within the grace carries on, and the session's later session_end replaces it, since
        /// the server counts the last one per session.
        /// </summary>
        public void Pause()
        {
            if (!_started || !_state.SessionOpen || _state.BackgroundSinceMs > 0)
                return;

            long now = _clock.NowMs;
            _state.ForegroundMs += Math.Max(0, now - _state.ForegroundSinceMs);
            _state.BackgroundSinceMs = now;
            _state.LastActiveMs = now;
            Enqueue(BirrEventRules.SESSION_END, SessionSummary(true), now, false);
            SaveState();
            Flush(true);
        }

        /// <summary>
        /// The app is back. The consent is read again - a privacy form may have changed it - and a
        /// background past the grace ends the session and starts the next.
        /// </summary>
        public void Resume()
        {
            if (!_started || _state.BackgroundSinceMs == 0)
                return;

            ApplyMode(ResolveMode());

            long now = _clock.NowMs;

            if (now - _state.BackgroundSinceMs > GraceMs)
            {
                EndSession(_state.BackgroundSinceMs);
                StartSession(now);
                SaveState();
                Flush();
                return;
            }

            _state.ForegroundSinceMs = now;
            _state.BackgroundSinceMs = 0;
            SaveState();

            if (_state.PendingDeletions.Count > 0)
                Flush(true);
        }

        /// <summary>
        /// "Delete my data": the old install_id is kept on disk until /ingest/delete accepts it, the
        /// queued Normal events (all of the old id) are dropped - the server deletes what it already
        /// has - and in Normal mode a new identity is made at once. Queued aggregate events carry no
        /// identity and stay.
        /// </summary>
        public void ResetData()
        {
            if (!string.IsNullOrEmpty(_state.InstallId) && !_state.PendingDeletions.Contains(_state.InstallId))
                _state.PendingDeletions.Add(_state.InstallId);

            _queue.Events.RemoveAll(queued => !queued.Aggregate);
            _state.InstallId = string.Empty;
            _state.InstallDate = string.Empty;
            _state.LastEventDay = string.Empty;

            if (_mode == BirrAnalyticsMode.Normal)
                CreateIdentity();

            SaveQueue();
            SaveState();
            FlowLogger.Log($"ResetData - the old install id waits for /ingest/delete; {_state.PendingDeletions.Count} deletion(s) pending.");
            Flush(true);
        }

        /// <summary>
        /// Sends what waits, one batch at a time, unless a send is under way or a retry is not due.
        /// Called on a session end and when the queue reaches the batch size; a pause, a full-screen ad
        /// and a deletion force it past a retry wait, since the app may not come back to send later.
        /// </summary>
        public void Flush(bool force = false)
        {
            if (!_started || _sending)
                return;

            long now = _clock.NowMs;

            if (!force && now < _state.NextRetryAtMs)
                return;

            if (_state.PendingDeletions.Count > 0)
            {
                string id = _state.PendingDeletions[0];
                var body = new StringBuilder("{\"game\":");
                _writer.AppendString(body, _settings.Game);
                body.Append(",\"key\":");
                _writer.AppendString(body, _settings.Key);
                body.Append(",\"install_id\":");
                _writer.AppendString(body, id);
                body.Append('}');

                _sending = true;
                _transport.Post(Url(DELETE_PATH), body.ToString(), result => OnDeleted(id, result));
                return;
            }

            DropExpired(now);

            while (_queue.Events.Count > 0)
            {
                List<BirrQueuedEventSVO> batch = TakeBatch(out string json);

                if (batch.Count == 0)
                    continue;

                _sending = true;
                _transport.Post(Url(INGEST_PATH), json, result => OnPosted(batch, result));
                return;
            }
        }

        private long GraceMs => _settings.BackgroundGraceSeconds * 1000L;

        private int BatchSize => _state.Detail == 2 ? _settings.BatchSizeDetail2 : _settings.BatchSizeDetail1;

        private BirrAnalyticsMode ResolveMode() => _resolver.Resolve(
            _state.HasGoogleConsent ? _state.GoogleAnalyticsStorage : (bool?) null,
            _device.ReadTcf(), _device.Region, _device.TimeZone);

        /// <summary>
        /// Normal: an identity is made if there is none (with first_open), and an open session that
        /// was never announced in Normal mode is announced now. Aggregate: the identity is deleted and
        /// the queued Normal events stripped to their aggregate form.
        /// </summary>
        private void ApplyMode(BirrAnalyticsMode mode)
        {
            BirrAnalyticsMode previous = _mode;
            _mode = mode;

            if (mode == BirrAnalyticsMode.Normal)
            {
                if (string.IsNullOrEmpty(_state.InstallId))
                {
                    CreateIdentity();
                    Enqueue(BirrEventRules.FIRST_OPEN, "{}", _clock.NowMs);
                }

                if (_state.SessionOpen && !_state.SessionStartSent)
                    AnnounceSession(_clock.NowMs);
            }
            else if (!string.IsNullOrEmpty(_state.InstallId) || previous == BirrAnalyticsMode.Normal)
            {
                Withdraw();
            }

            if (previous != mode)
                FlowLogger.Log($"ApplyMode - {previous} to {mode}.");

            SaveState();
        }

        private void CreateIdentity()
        {
            _state.InstallId = Guid.NewGuid().ToString("D");
            _state.InstallDate = Day(_clock.NowMs);
            _state.LastEventDay = string.Empty;
        }

        /// <summary>
        /// No personal data leaves after a withdrawal: the old id waits on disk for /ingest/delete, which
        /// is sent before any batch, the id leaves the device, and each queued Normal event is cut down
        /// or dropped. Aggregate mode starts at once, without waiting for the deletion.
        /// </summary>
        private void Withdraw()
        {
            if (!string.IsNullOrEmpty(_state.InstallId) && !_state.PendingDeletions.Contains(_state.InstallId))
                _state.PendingDeletions.Add(_state.InstallId);

            _state.InstallId = string.Empty;
            _state.InstallDate = string.Empty;
            _state.LastEventDay = string.Empty;
            _state.SessionStartSent = false;

            for (int i = _queue.Events.Count - 1; i >= 0; i--)
            {
                BirrQueuedEventSVO queued = _queue.Events[i];

                if (queued.Aggregate)
                    continue;

                if (_rules.IsSentInAggregate(queued.Name))
                {
                    queued.Aggregate = true;
                    queued.DayFirst = 0;
                }
                else
                {
                    _queue.Events.RemoveAt(i);
                }
            }

            SaveQueue();
        }

        private void StartSession(long now)
        {
            _state.SessionNumber++;
            _state.SessionOpen = true;
            _state.SessionStartSent = false;
            _state.ForegroundSinceMs = now;
            _state.ForegroundMs = 0;
            _state.BackgroundSinceMs = 0;
            _state.LastActiveMs = now;
            _state.LevelsPlayed = 0;
            _state.LevelStarts = 0;
            _state.RvOffer = 0;
            _state.RvShow = 0;
            _state.RvReward = 0;
            AnnounceSession(now);
        }

        private void AnnounceSession(long now)
        {
            if (_mode != BirrAnalyticsMode.Normal)
                return;

            Enqueue(BirrEventRules.SESSION_START, "{\"session\":" + _state.SessionNumber + "}", now);
            _state.SessionStartSent = true;
        }

        /// <summary>The open session's summary, stamped at the moment it ended - the last activity, or the start of the background that ended it.</summary>
        private void EndSession(long endMs)
        {
            if (_state.BackgroundSinceMs == 0)
                _state.ForegroundMs += Math.Max(0, endMs - _state.ForegroundSinceMs);

            Enqueue(BirrEventRules.SESSION_END, SessionSummary(false), endMs);
            CarryOpenLevel();
            _state.SessionOpen = false;
            _state.SessionStartSent = false;
            _state.BackgroundSinceMs = 0;
        }

        /// <summary>
        /// A level open when its session ends stays open: the player may finish it in the next
        /// session, and every session_end until then reports it. Its time so far is banked, since
        /// the next session's foreground time starts again from zero.
        /// </summary>
        private void CarryOpenLevel()
        {
            if (!_state.LevelOpen)
                return;

            _state.OpenLevelEarlierMs = OpenLevelMs();
            _state.OpenLevelForegroundMs = 0;
        }

        /// <summary>The open level's foreground time, the sessions before this one included.</summary>
        private long OpenLevelMs() => _state.OpenLevelEarlierMs + Math.Max(0, _state.ForegroundMs - _state.OpenLevelForegroundMs);

        /// <summary>
        /// session_end's fields from the banked foreground time: the session, its duration and counts,
        /// <c>provisional: 1</c> on the one a pause sends, and the level still open, if any - started in
        /// this session or an earlier one.
        /// </summary>
        private string SessionSummary(bool provisional)
        {
            var p = new StringBuilder("{\"session\":").Append(_state.SessionNumber)
                .Append(",\"duration_s\":").Append(Math.Max(0, _state.ForegroundMs) / 1000)
                .Append(",\"levels_played\":").Append(_state.LevelsPlayed)
                .Append(",\"rv\":{\"offer\":").Append(_state.RvOffer)
                .Append(",\"show\":").Append(_state.RvShow)
                .Append(",\"reward\":").Append(_state.RvReward)
                .Append('}');

            if (provisional)
                p.Append(",\"provisional\":1");

            if (_state.LevelOpen)
            {
                p.Append(",\"open_level\":{\"level\":").Append(_state.OpenLevel);

                if (_state.OpenLevelAttempt >= 0)
                    p.Append(",\"attempt\":").Append(_state.OpenLevelAttempt);

                p.Append(",\"duration_s\":").Append(OpenLevelMs() / 1000).Append('}');
            }

            return p.Append('}').ToString();
        }

        /// <summary>
        /// The session summary's counts: a level ended, an rv offered, an rv ad shown, an rv ad closed
        /// with its reward given (<c>ad_close</c> carrying <c>rewarded</c> true), and the levels started
        /// for session_index.
        /// </summary>
        private void Count(AnalyticsEventVO analyticsEvent)
        {
            switch (analyticsEvent.Name)
            {
                case BirrEventRules.LEVEL_START:
                    _state.LevelStarts++;
                    _state.LevelOpen = Long(analyticsEvent, "level", out long level);
                    _state.OpenLevel = level;
                    _state.OpenLevelAttempt = Long(analyticsEvent, "attempt", out long attempt) ? attempt : -1;
                    _state.OpenLevelForegroundMs = _state.ForegroundMs + Math.Max(0, _clock.NowMs - _state.ForegroundSinceMs);
                    _state.OpenLevelEarlierMs = 0;
                    break;
                case BirrEventRules.LEVEL_END:
                    _state.LevelsPlayed++;
                    _state.LevelOpen = false;
                    break;
                case BirrEventRules.LEVEL_QUIT:
                case BirrEventRules.LEVEL_RESTART:
                case BirrEventRules.LEVEL_ABANDONED:
                    _state.LevelOpen = false;
                    break;
                case BirrEventRules.RV_OFFER: _state.RvOffer++; break;
                case BirrEventRules.AD_SHOW when Text(analyticsEvent, "format") == "rv": _state.RvShow++; break;
                case BirrEventRules.AD_CLOSE when Text(analyticsEvent, "format") == "rv" && IsTrue(analyticsEvent, "rewarded"): _state.RvReward++; break;
            }
        }

        private bool IsFullScreenAd(AnalyticsEventVO analyticsEvent)
        {
            if (analyticsEvent.Name != BirrEventRules.AD_SHOW)
                return false;

            string format = Text(analyticsEvent, "format");
            return format == "inter" || format == "rv";
        }

        private bool Long(AnalyticsEventVO analyticsEvent, string name, out long value)
        {
            foreach (AnalyticsParameterVO parameter in analyticsEvent.Parameters)
            {
                if (parameter.Name != name) continue;

                if (parameter.Kind == AnalyticsParameterKind.Long)
                {
                    value = parameter.LongValue;
                    return true;
                }

                return long.TryParse(parameter.ValueText, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
            }

            value = 0;
            return false;
        }

        private bool Has(AnalyticsEventVO analyticsEvent, string name)
        {
            foreach (AnalyticsParameterVO parameter in analyticsEvent.Parameters)
                if (parameter.Name == name)
                    return true;

            return false;
        }

        private string Text(AnalyticsEventVO analyticsEvent, string name)
        {
            foreach (AnalyticsParameterVO parameter in analyticsEvent.Parameters)
                if (parameter.Name == name)
                    return parameter.ValueText;

            return string.Empty;
        }

        private bool IsTrue(AnalyticsEventVO analyticsEvent, string name)
        {
            foreach (AnalyticsParameterVO parameter in analyticsEvent.Parameters)
                if (parameter.Name == name)
                    return parameter.Kind == AnalyticsParameterKind.Bool ? parameter.BoolValue
                        : parameter.Kind == AnalyticsParameterKind.Long ? parameter.LongValue != 0
                        : parameter.ValueText == "1" || parameter.ValueText == "true";

            return false;
        }

        private string Url(string path) => (_settings.BaseUrl ?? string.Empty).TrimEnd('/') + path;

        /// <summary>
        /// One event onto the queue. A provisional session_end takes no day_first: the server keeps
        /// only the session's last session_end, and a day_first on one it replaces would be lost.
        /// </summary>
        private void Enqueue(string name, string p, long t, bool canCarryDayFirst = true)
        {
            bool aggregate = _mode == BirrAnalyticsMode.Aggregate;

            if (aggregate && !_rules.IsSentInAggregate(name))
                return;

            int dayFirst = 0;

            if (!aggregate && canCarryDayFirst && _rules.CanCarryDayFirst(name))
            {
                string day = Day(t);

                if (day != _state.LastEventDay)
                {
                    dayFirst = 1;
                    _state.LastEventDay = day;
                }
            }

            _queue.Events.Add(new BirrQueuedEventSVO
            {
                Id = Guid.NewGuid().ToString("D"),
                T = t,
                Name = name,
                Session = _state.SessionNumber,
                DayFirst = dayFirst,
                Aggregate = aggregate,
                P = p
            });

            DropExpired(_clock.NowMs);

            int over = _queue.Events.Count - _settings.QueueMaxEvents;

            if (over > 0)
                _queue.Events.RemoveRange(0, over);

            SaveQueue();
        }

        private void DropExpired(long now)
        {
            long oldest = now - _settings.QueueMaxAgeDays * 86400000L;
            int removed = _queue.Events.RemoveAll(queued => queued.T < oldest);

            if (removed > 0)
                SaveQueue();
        }

        /// <summary>
        /// The next batch: events of the first one's mode, in order, at most the request limit and the
        /// byte limit. An event the current detail level does not send from this install leaves the
        /// queue here, so the batch is labelled with the settings it was really filtered by.
        /// </summary>
        private List<BirrQueuedEventSVO> TakeBatch(out string json)
        {
            bool aggregate = _queue.Events[0].Aggregate;
            bool sampled = _sampler.IsSampled(_state.InstallId, _state.Sample);
            var batch = new List<BirrQueuedEventSVO>();
            var events = new StringBuilder();
            string head = Head(aggregate);
            int bytes = Encoding.UTF8.GetByteCount(head) + 2;

            for (int i = 0; i < _queue.Events.Count && batch.Count < _requestLimit; i++)
            {
                BirrQueuedEventSVO queued = _queue.Events[i];

                if (queued.Aggregate != aggregate)
                    continue;

                if (!aggregate && _state.Detail == 2 && !sampled && _rules.IsSampledAtDetail2(queued.Name))
                {
                    _queue.Events.RemoveAt(i--);
                    continue;
                }

                string one = Event(queued, aggregate);
                int size = Encoding.UTF8.GetByteCount(one) + (batch.Count > 0 ? 1 : 0);

                if (batch.Count > 0 && bytes + size > _settings.MaxBytesPerRequest)
                    break;

                if (batch.Count > 0)
                    events.Append(',');

                events.Append(one);
                bytes += size;
                batch.Add(queued);
            }

            SaveQueue();
            json = head + events + "]}";
            return batch;
        }

        private string Head(bool aggregate)
        {
            var json = new StringBuilder("{\"schema\":").Append(SCHEMA)
                .Append(",\"detail\":").Append(_state.Detail)
                .Append(",\"sample\":");
            _writer.AppendNumber(json, _state.Sample);
            json.Append(",\"game\":");
            _writer.AppendString(json, _settings.Game);
            json.Append(",\"key\":");
            _writer.AppendString(json, _settings.Key);

            if (aggregate)
            {
                json.Append(",\"consent\":0");
            }
            else
            {
                json.Append(",\"install_id\":");
                _writer.AppendString(json, _state.InstallId);
                json.Append(",\"install_date\":");
                _writer.AppendString(json, _state.InstallDate);
            }

            json.Append(",\"app_version\":");
            _writer.AppendString(json, Cut(_device.AppVersion, 32));
            json.Append(",\"platform\":");
            _writer.AppendString(json, PlatformName());
            return json.Append(",\"events\":[").ToString();
        }

        private string Event(BirrQueuedEventSVO queued, bool aggregate)
        {
            var json = new StringBuilder("{\"id\":");
            _writer.AppendString(json, queued.Id);
            json.Append(",\"t\":").Append(queued.T.ToString(CultureInfo.InvariantCulture)).Append(",\"name\":");
            _writer.AppendString(json, queued.Name);
            json.Append(",\"session\":").Append(queued.Session.ToString(CultureInfo.InvariantCulture));

            if (!aggregate)
                json.Append(",\"day_first\":").Append(queued.DayFirst);

            return json.Append(",\"p\":").Append(string.IsNullOrEmpty(queued.P) ? "{}" : queued.P).Append('}').ToString();
        }

        /// <summary>
        /// Accepted: the batch leaves the queue - events the server rejected one by one included - and
        /// the server's detail settings are kept. A refusal a resend cannot change (400, 401, 403,
        /// 422) drops the batch and says so. Anything else - no network, 404, 408, 413, 429, a 5xx
        /// such as the free plan's 503 daily_cap - waits, doubling, and resends the same ids; a 413
        /// halves the batch too.
        /// </summary>
        private void OnPosted(List<BirrQueuedEventSVO> batch, BirrPostResultVO result)
        {
            _sending = false;

            if (result.Succeeded)
            {
                Remove(batch);
                ReadSettings(result.Body);
                _state.RetryAttempt = 0;
                _state.NextRetryAtMs = 0;
                _requestLimit = _settings.MaxEventsPerRequest;
                SaveState();
                Flush();
                return;
            }

            if (IsFinalRefusal(result.Status))
            {
                Remove(batch);
                FlowLogger.LogError($"OnPosted - /ingest refused {batch.Count} event(s) with {result.Status}; they are dropped. {result.Body}");
                Flush();
                return;
            }

            if (result.Status == 413)
                _requestLimit = Math.Max(1, batch.Count / 2);

            ScheduleRetry(result.Status, $"a batch of {batch.Count} event(s)");
        }

        /// <summary>The same rule as a batch: done on success, given up on a refusal a resend cannot change, retried after the backoff otherwise.</summary>
        private void OnDeleted(string id, BirrPostResultVO result)
        {
            _sending = false;

            if (result.Succeeded || IsFinalRefusal(result.Status))
            {
                _state.PendingDeletions.Remove(id);
                _state.RetryAttempt = 0;
                _state.NextRetryAtMs = 0;
                SaveState();

                if (!result.Succeeded)
                    FlowLogger.LogError($"OnDeleted - /ingest/delete refused the old install id with {result.Status}; it is not retried. {result.Body}");

                Flush();
                return;
            }

            ScheduleRetry(result.Status, "the deletion of the old install id");
        }

        private void ScheduleRetry(int status, string what)
        {
            _state.RetryAttempt++;
            long wait = Math.Min((long) _settings.RetryFirstSeconds << Math.Min(_state.RetryAttempt - 1, 20), _settings.RetryMaxSeconds);
            _state.NextRetryAtMs = _clock.NowMs + wait * 1000L;
            SaveState();
            FlowLogger.LogWarning($"Retry - the server answered {status}; {what} is sent again in {wait} s.");
        }

        private bool IsFinalRefusal(int status) => status == 400 || status == 401 || status == 403 || status == 422;

        private void Remove(List<BirrQueuedEventSVO> batch)
        {
            var ids = new HashSet<string>();

            foreach (BirrQueuedEventSVO queued in batch)
                ids.Add(queued.Id);

            _queue.Events.RemoveAll(queued => ids.Contains(queued.Id));
            SaveQueue();
        }

        private void ReadSettings(string body)
        {
            if (string.IsNullOrWhiteSpace(body))
                return;

            BirrIngestResponseVO response;

            try
            {
                response = JsonUtility.FromJson<BirrIngestResponseVO>(body);
            }
            catch (Exception exception)
            {
                FlowLogger.LogWarning($"ReadSettings - the /ingest answer is not JSON: {exception.Message}");
                return;
            }

            if (response == null)
                return;

            if (response.detail == 1 || response.detail == 2)
                _state.Detail = response.detail;

            if (response.sample >= 0 && response.sample <= 1)
                _state.Sample = response.sample;
        }

        private string Cut(string text, int length)
        {
            text ??= string.Empty;
            return text.Length > length ? text.Substring(0, length) : text;
        }

        /// <summary>What /ingest takes as a platform: lower-case a-z, 0-9 and '_', at most 16.</summary>
        private string PlatformName()
        {
            var name = new StringBuilder();

            foreach (char c in (_device.Platform ?? string.Empty).ToLowerInvariant())
                if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_')
                    name.Append(c);

            return Cut(name.ToString(), 16);
        }

        private void ReportOnce(string name, string message)
        {
            if (_reportedNames.Add(name ?? string.Empty))
                FlowLogger.Log(message);
        }

        private string Day(long ms) => DateTimeOffset.FromUnixTimeMilliseconds(ms).UtcDateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        private void Load()
        {
            _state = Read<BirrStateSVO>(STATE_FILE) ?? new BirrStateSVO();
            _queue = Read<BirrQueueSVO>(QUEUE_FILE) ?? new BirrQueueSVO();
            _queue.Events ??= new List<BirrQueuedEventSVO>();
            _state.PendingDeletions ??= new List<string>();
            _mode = string.IsNullOrEmpty(_state.InstallId) ? BirrAnalyticsMode.Aggregate : BirrAnalyticsMode.Normal;
        }

        private T Read<T>(string name) where T : class
        {
            string text = _storage.Read(name);

            if (string.IsNullOrEmpty(text))
                return null;

            try
            {
                return JsonUtility.FromJson<T>(text);
            }
            catch (Exception exception)
            {
                FlowLogger.LogWarning($"Load - {name} could not be read and starts empty: {exception.Message}");
                return null;
            }
        }

        private void SaveState() => _storage.Write(STATE_FILE, JsonUtility.ToJson(_state));

        private void SaveQueue() => _storage.Write(QUEUE_FILE, JsonUtility.ToJson(_queue));
    }
}
