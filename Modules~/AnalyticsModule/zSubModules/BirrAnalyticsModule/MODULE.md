# BirrAnalytics

## Purpose
The Birr Studio plug for the Analytics module: one provider behind `IAnalyticsProvider` that queues
pseudonymous gameplay and revenue events on the device and posts them in batches to Birr Projects'
own ingest endpoint, so the studio keeps its numbers after a game is handed to a publisher.

## Concepts
birr analytics, BirrAnalytics, Birr Projects, ingest, batch, offline queue, install_id,
pseudonymous, aggregate mode, consent, TCF, IABTCF_gdprApplies, analytics_storage, detail level,
sampling, session, session_end, level_end, boosters, ad_revenue, iap, BirrAnalyticsProvider,
BirrAnalyticsTracker, CD_BirrAnalytics

## Using it
1. A `CD_BirrAnalytics` of the game's own (Create > FlowIoC > BirrAnalyticsModule > Data), with the
   **Game** slug and **Key** from Birr Projects, filed in `AnalyticsServiceRoot`'s Shared
   Scriptables. Without Game and Key the plug logs an error and collects nothing.
2. `AnalyticsServiceRoot` > Sub Context Types > Add > `BirrAnalyticsServiceContext`, **AutoSetup** on.
3. The game logs the contract's events through `IAnalyticsService`, from the Commands that decided
   them - the same events every other plug receives:
   - `level_start` { `level`, `attempt` }
   - `level_end` { `level`, `attempt`, `retries`, `result` (`complete` / `fail` / `quit`),
     `duration_s`, `boosters` {id: count}, `rv` {`offer`, `show`, `reward`} } - the two maps through
     `.With("boosters", counts)` and `.With("rv", new[] { new AnalyticsParameterVO("offer", 1L), ... })`.
     A quit is logged on app close too. Booster use is a field here, never an event of its own.
   - `rv_offer` / `rv_show` / `rv_reward` { `placement` }
   - `ad_revenue` { `format`, `network`, `placement`, `revenue_usd` } from Ads' `Outgoing.RevenuePaid`
     (MAX's `OnAdRevenuePaidEvent`).
   - `iap` { `product`, `price`, `currency` } for a store-confirmed purchase.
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
- **Detail level filters at send time.** Events at level 2 that only sampled installs send leave
  the queue when a batch is built, so a batch's `detail` and `sample` are the settings it was really
  filtered by. `day_first` goes only on kinds sent at every level, so sampling never loses it.
- **Sent on a session end, a pause, or a full batch** (50 at level 1, 200 at level 2), never on a
  plain launch. One request at a time; after an accepted one the rest follows at once.
- **Retry:** no network, 413, 429, 404 and server errors wait - 10 s doubling to 15 min - and resend
  the same ids; a 413 also halves the request. 400, 401, 403 and 422 drop the batch with an error,
  since a resend cannot change them. Retries ride on the next trigger; the plug runs no timer.
- **The Editor logs instead of posting** unless `SendFromEditor` is ticked, so a test session never
  reaches a game's numbers.
- **Sessions:** a background within 30 s keeps the session; `duration_s` is foreground time. A
  session left open by a killed app ends at its last activity on the next launch.
- **Maps in the core.** `AnalyticsParameterKind.Map` was added for `boosters` and `rv`; the trimmer
  flattens a map to `rv_offer` for Firebase and Facebook, so their plugs were not changed.

## Known gaps
- The ingest endpoint does not exist yet (Birr Projects TODO 074); the plug has only met the
  tests' fake. First real use is RollEm Coaster beside GA4.
- Not run on a device yet: the Android SharedPreferences read and the iOS PlayerPrefs read of the
  TCF keys, and the region read, are untested on hardware.
- "Delete my data" drops the queue and makes a new id but sends no delete request - its endpoint is
  not designed - and nothing shows the player their `install_id` yet.
- No consent screen of its own (planned for games Birr publishes itself).
- The queue file is rewritten on every event; fine for a game's rate, not for a firehose.

<!-- FLOWIOC:BEGIN version=1 hash=1ecdb7b7 | generated by Tools/FlowIoC/Module Scanner - do not edit inside this block -->
**Kind** Sub · **Assemblies** Modules.BirrAnalytics
**Root** BirrAnalyticsServiceRoot → BirrAnalyticsServiceContext
**Services** IBirrClock, IBirrDevice, IBirrStorage, IBirrTransport
<!-- FLOWIOC:END -->
