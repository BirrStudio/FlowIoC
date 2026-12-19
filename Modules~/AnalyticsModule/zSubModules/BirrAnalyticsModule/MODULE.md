# BirrAnalytics

## Purpose
The Birr Studio plug for the Analytics module: one provider behind `IAnalyticsProvider` that queues
pseudonymous gameplay and revenue events on the device and posts them in batches to Birr Projects'
own ingest endpoint, so the studio keeps its numbers after a game is handed to a publisher.

## Concepts
birr analytics, BirrAnalytics, Birr Projects, ingest, batch, offline queue, install_id,
pseudonymous, aggregate mode, consent, TCF, IABTCF_gdprApplies, analytics_storage, detail level,
sampling, schema 2, session, session_end, ftue_step, ad_show, ad_close, rv_offer, screen, level_start,
level_end, level profile, custom event, c_, Track, boosters, ad_revenue, iap, BirrEvents,
BirrAnalyticsProvider, BirrAnalyticsTracker, CD_BirrAnalytics

## Using it
1. A `CD_BirrAnalytics` of the game's own (Create > FlowIoC > BirrAnalyticsModule > Data), with the
   **Game** slug and **Key** from Birr Projects (project > Durum > Analitik anahtarları), filed in
   `AnalyticsServiceRoot`'s Shared Scriptables. Without Game and Key the plug logs an error and
   collects nothing. **BaseUrl** is the ingest server, `https://ingest.birrstudio.com`.
2. `AnalyticsServiceRoot` > Sub Context Types > Add > `BirrAnalyticsServiceContext`, **AutoSetup** on.
3. The game logs schema 2's events through `IAnalyticsService`, from the Commands that decided
   them, built by `BirrEvents` so no name or required field is typed by hand -
   `_analytics.Log(_events.LevelEnd(new BirrLevelEndVO { Level = 3, Result = BirrLevelResult.Fail, ... }))`.
   Every other plug receives the same events.
   - Core, every game: `FtueStep`, `AdShow` / `AdClose` (`inter`, `rv`, `banner`; `rewarded` on an rv's
     close feeds the session's reward count), `AdRevenue` (from Ads' `Outgoing.RevenuePaid`, MAX's
     `OnAdRevenuePaidEvent`, in USD), `RvOffer` (with `accepted`), `Iap` (store-confirmed),
     `Screen`.
   - The `level` profile: `LevelStart` (the plug fills `session_index` when it is left out) and
     `LevelEnd` - booster use is a field here, never an event of its own; a quit is logged on app
     close too. The `match` profile is still to be defined.
   - Temporary, for a game that already logs them to GA4: `level_quit`, `level_restart` and
     `level_abandoned` (needs `level`) are sent as they are, in Aggregate mode too; the server
     stores each as `level_end` `result=quit` with a reason.
   - Custom: `_events.Track("c_shop_open", ("tab", "gems"), ("items", 3))` - `c_` + a-z, 0-9 and '_',
     40 characters, up to 16 flat fields, 1 KB. One that breaks a rule is not sent, with a warning.
   `first_open`, `session_start` and `session_end` are the plug's own; a game's copy is skipped.
   Any other name reaches the other plugs but not Birr Projects, with one line saying so.
4. Consent needs nothing more: the plug reads the TCF keys a CMP left on the device and the
   `SetConsent` the game already hands the Analytics module (Consent's hand-over, or the
   Publishing Connector's).

## Decisions
- **Pseudonymous, never anonymous.** The `install_id` is personal data under GDPR; no code, doc or
  UI here calls the data anonymous. No GAID/IDFA, no device id, no user id, no user property.
- **One engine, four seams.** `BirrAnalyticsTracker` holds the whole contract and reaches the device
  through `IBirrClock`, `IBirrStorage`, `IBirrTransport` and `IBirrDevice`, so the EditMode tests in
  `FlowIoC.Dev.Editor.ModuleTests` drive it with a hand-set clock and a hand-answered POST. The
  provider only builds it and forwards focus changes.
- **Consent order:** the game's Google consent answer (`analytics_storage`, remembered across
  launches) decides; without one the TCF keys - `IABTCF_gdprApplies` 0 is Normal, otherwise purposes
  1 and 7-9 must all be '1'; with no signal the region and the IANA time zone decide, and EEA/UK or
  unsure is Aggregate. Turkey (`Europe/Istanbul`) is outside.
- **Each queued event keeps its capture mode; a batch never mixes modes.** A withdrawal deletes the
  id and cuts every queued Normal event to its aggregate form or drops it; a later consent makes a
  new id (with `first_open`, and a `session_start` for the open session) and never back-fills the
  queued aggregate events.
- **Schema 2.** Every packet says `"schema": 2`; the server answers 422 to anything older.
- **Detail level filters at send time.** At level 2 only `rv_offer` and `screen` are sampled; they
  leave the queue when a batch is built, so a batch's `detail` and `sample` are the settings it was
  really filtered by. `day_first` goes on any event but those two, so sampling never loses it.
- **Sent on a session end, a full batch** (50 at level 1, 200 at level 2), **and at once on a
  pause, a full-screen ad opening (`ad_show` inter or rv), and the app quitting** - past a retry
  wait too, at every detail level - because drop-off analysis needs the last events and the app may
  not come back. Never on a plain launch. One request at a time; after an accepted one the rest
  follows at once. Offline, the queue is already on disk.
- **A pause sends a provisional `session_end` first.** Before the pause's send the plug queues the
  session so far with `provisional: 1`, and the level left open in it as `open_level` {`level`,
  `attempt`, `duration_s`} - from the last `level_start` with no `level_end` or quit event after
  it. A level outlives its session: every session_end, provisional or final, reports it until its
  end event comes, even launches later, and its `duration_s` adds up the foreground time of every
  session it spanned. A player who never comes back has then reported the end; one who returns inside the grace
  carries on, and the final `session_end` of the same session replaces it, because the server keeps
  the last one. The provisional one takes no `day_first`, which a replaced event would lose. The
  plug sees no moves or progress before `level_end`, so `open_level` has none.
- **The pause is Unity's OnApplicationPause, not focus.** It reaches the plug's context through the
  Root it is listed on (`PauseContext` / `ResumeContext`). A full-screen ad takes the focus without
  pausing, and its 30 seconds would otherwise end the session.
- **Session rv counts come from the ad events:** offers from `rv_offer`, shows from `ad_show` rv,
  rewards from `ad_close` rv with `rewarded` true - schema 2 has no `rv_show` / `rv_reward`.
- **Retry:** no network, 413, 429, 404 and server errors wait - 10 s doubling to 15 min - and resend
  the same ids; a 413 also halves the request. 400, 401, 403 and 422 drop the batch with an error,
  since a resend cannot change them. Retries ride on the next trigger; the plug runs no timer.
- **A consent withdrawal deletes on the server too** (owner's decision, 2026-12-18): the old id goes
  to `/ingest/delete` like a reset's, and Aggregate mode starts at once without waiting for it.
- **"Delete my data" goes to `/ingest/delete`.** `ResetData` keeps the old `install_id` on disk,
  drops the queued Normal events (all of the old id - the server deletes what it already has),
  makes the new id, and sends `{game, key, install_id}` before any batch. The same retry rule as a
  batch applies; a 400, 401 or 403 gives it up with an error.
- **What `/ingest` takes is enforced here too:** `app_version` cut to 32, `platform` reduced to
  lower-case a-z, 0-9 and '_' and cut to 16, at most 200 events and 64 KB a request. A 503
  (`daily_cap`, `ingest_closed`) is retried like any server error. Events the server rejects one by
  one are counted in `rejected` and leave the queue with the accepted ones.
- **The state file is written to survive a kill or a power cut.** It holds the `install_id`, and
  losing it counts the player as a new install. A write reaches the disk in a temporary file and
  replaces the old one in one rename; a read falls back to the temporary file when the real one is
  missing or empty. Up to Analytics 1.5.1 the plug deleted the old file before moving the new one
  in, and a kill between the two left no state at all - the mistake LocalSave had already fixed.
- **The Editor logs instead of posting** unless `SendFromEditor` is ticked, so a test session never
  reaches a game's numbers.
- **Sessions:** a background within 30 s keeps the session; `duration_s` is foreground time. A
  session left open by a killed app ends at its last activity on the next launch.
- **Maps in the core.** `AnalyticsParameterKind.Map` was added for `boosters` and `rv`; the trimmer
  flattens a map to `rv_offer` for Firebase and Facebook, so their plugs were not changed.

## Known gaps
- `/ingest` and `/ingest/delete` are live at `ingest.birrstudio.com`, but the plug has only met
  the tests' fake; a game key and a device test are still to come. First real use is RollEm Coaster beside GA4.
- Not run on a device yet: the Android SharedPreferences read and the iOS PlayerPrefs read of the
  TCF keys, and the region read, are untested on hardware.
- Nothing shows the player their `install_id` yet.
- A named event missing a required field is still sent, with one line saying so; the server drops
  it. Values are not checked: `progress` 0-100, `currency` three letters.
- No consent screen of its own (planned for games Birr publishes itself).
- The queue file is rewritten on every event; fine for a game's rate, not for a firehose.

<!-- FLOWIOC:BEGIN version=1 hash=1ecdb7b7 | generated by Tools/FlowIoC/Module Scanner - do not edit inside this block -->
**Kind** Sub · **Assemblies** Modules.BirrAnalytics
**Root** BirrAnalyticsServiceRoot → BirrAnalyticsServiceContext
**Services** IBirrClock, IBirrDevice, IBirrStorage, IBirrTransport
<!-- FLOWIOC:END -->
