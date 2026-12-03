using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Extensions;
using Firebase.RemoteConfig;
using FlowIoC.ConsoleModule;
using Modules.RemoteConfigModule.Enums;
using Modules.FirebaseInitModule.Services;
using Modules.RemoteConfigModule.Services;

namespace Modules.RemoteConfigModule.FirebaseRemoteConfigModule.Services
{
    /// <summary>
    /// Firebase Remote Config behind the socket, compiled against SDK 14.2.0. The bring-up is
    /// FirebaseInitModule's one dependency check, then EnsureInitializedAsync, so the values activated on an earlier
    /// launch are readable before anything is fetched. Only values the backend set are handed on:
    /// Firebase answers a key it never received with a static default ("", false, 0), and the
    /// module reads that as no value, so the caller keeps its own default.
    /// </summary>
    public class FirebaseRemoteConfigProvider : IRemoteConfigProvider
    {
        private const int INITIALIZE_ATTEMPTS = 20;
        private const int INITIALIZE_RETRY_MILLISECONDS = 500;

        private readonly IFirebaseInitService _firebase;
        private FirebaseRemoteConfig _config;

        public FirebaseRemoteConfigProvider(IFirebaseInitService firebase) => _firebase = firebase;

        public string Name => "Firebase";

        public IReadOnlyDictionary<string, string> ActiveValues
        {
            get
            {
                var values = new Dictionary<string, string>();

                if (_config == null)
                    return values;

                foreach (KeyValuePair<string, ConfigValue> pair in _config.AllValues)
                    if (pair.Value.Source == ValueSource.RemoteValue)
                        values[pair.Key] = pair.Value.StringValue;

                return values;
            }
        }

        // Firebase is checked once for the app, by FirebaseInitModule: a check of the plug's own
        // would run beside Analytics' and a game's Crashlytics gate, and Firebase refuses a check
        // while another runs.
        public void Initialize(Action<bool> ready)
        {
            ready = Once(ready);

            _firebase.WhenReady(available =>
            {
                if (!available)
                {
                    ready(false);
                    return;
                }

                EnsureInitialized(ready, 1);
            });
        }

        // A game that still runs a dependency check of its own makes Remote Config's calls refused
        // while it lasts. The initialize alone is asked again, from a bounded budget; no check is
        // started here, because a second check is what kept the first one refusing.
        private void EnsureInitialized(Action<bool> ready, int attempt)
        {
            Task<ConfigInfo> initialize;

            try
            {
                _config = FirebaseRemoteConfig.DefaultInstance;
                initialize = _config.EnsureInitializedAsync();
            }
            catch (Exception exception)
            {
                initialize = Task.FromException<ConfigInfo>(exception);
            }

            initialize.ContinueWithOnMainThread(task => Guard(() =>
            {
                if (!task.IsCompletedSuccessfully)
                {
                    string reason = task.Exception?.GetBaseException().Message ?? "no message";
                    _config = null;

                    if (attempt < INITIALIZE_ATTEMPTS)
                    {
                        FlowLogger.Log($"Initialize - Remote Config was refused, attempt {attempt}; asking again: {reason}");
                        Task.Delay(INITIALIZE_RETRY_MILLISECONDS)
                            .ContinueWithOnMainThread(_ => Guard(() => EnsureInitialized(ready, attempt + 1), () => ready(false)));
                        return;
                    }

                    FlowLogger.LogWarning($"Initialize - Remote Config did not initialize after {attempt} attempt(s): {reason}");
                    ready(false);
                    return;
                }

                FlowLogger.Log("Initialize - Firebase Remote Config is available.");
                ready(true);
            }, () => ready(false)));
        }

        public void FetchAndActivate(TimeSpan minimumInterval, TimeSpan timeout, Action<RemoteConfigFetchResult> done)
        {
            done = Once(done);
            FirebaseRemoteConfig config = _config;

            if (config == null)
            {
                done(RemoteConfigFetchResult.Failed);
                return;
            }

            var settings = new ConfigSettings
            {
                FetchTimeoutInMilliseconds = (ulong) Math.Max(0, timeout.TotalMilliseconds),
                MinimumFetchIntervalInMilliseconds = (ulong) Math.Max(0, minimumInterval.TotalMilliseconds)
            };

            Action failed = () => done(RemoteConfigFetchResult.Failed);

            Run(() => config.SetConfigSettingsAsync(settings))
                .ContinueWithOnMainThread(_ => Guard(() => Run(() => config.FetchAsync(minimumInterval))
                    .ContinueWithOnMainThread(fetch => Guard(() =>
                    {
                        if (!fetch.IsCompletedSuccessfully)
                        {
                            bool throttled = config.Info.LastFetchFailureReason == FetchFailureReason.Throttled;
                            FlowLogger.LogWarning("Fetch - " + (throttled ? "throttled by the backend" : "failed") + ": " +
                                                  (fetch.Exception?.GetBaseException().Message ?? "no message"));
                            done(throttled ? RemoteConfigFetchResult.Throttled : RemoteConfigFetchResult.Failed);
                            return;
                        }

                        Run(() => config.ActivateAsync()).ContinueWithOnMainThread(activate => Guard(() =>
                        {
                            if (!activate.IsCompletedSuccessfully)
                            {
                                FlowLogger.LogWarning("Fetch - fetched, but the values did not activate: " +
                                                      (activate.Exception?.GetBaseException().Message ?? "no message"));
                                done(RemoteConfigFetchResult.Failed);
                                return;
                            }

                            done(RemoteConfigFetchResult.Succeeded);
                        }, failed));
                    }, failed)), failed));
        }

        // A continuation that throws ends inside the task it returns, where nobody looks; the
        // module would then wait on a callback that never comes. Every body runs here instead,
        // and a throw answers the failure once.
        private void Guard(Action body, Action onThrow)
        {
            try
            {
                body();
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"Firebase Remote Config threw in a callback: {exception.Message}");
                onThrow();
            }
        }

        private Action<T> Once<T>(Action<T> callback)
        {
            bool called = false;

            return value =>
            {
                if (called) return;
                called = true;
                callback(value);
            };
        }

        // A call the SDK refuses by throwing becomes a faulted task, so every path answers once.
        private Task Run(Func<Task> call)
        {
            try
            {
                return call() ?? Task.CompletedTask;
            }
            catch (Exception exception)
            {
                return Task.FromException(exception);
            }
        }
    }
}
