# Analytics

## Purpose
Takes an analytics event - a name and its parameters - from any module through `IAnalyticsService`
and hands it to every SDK plugged into its socket, queueing for one that is still coming up; the
game never learns which SDKs those are.

## Concepts
analytics, event, log event, track, tracking, user property, user id, consent, provider, plug,
socket, Firebase, Facebook, Birr, BirrAnalytics, funnel, IAnalyticsService, IAnalyticsProvider, AnalyticsEventVO

## Using it
1. `AnalyticsServiceRoot` into the scene the game boots from, Initialize Order -86. `CD_Analytics`
   ships filed on its adapter: `HoldUntilConsent` (off), no `Filters`.
2. The SDKs the game wants, their own setup done, and their define where the plug's card says so.
3. On the Root, Add Sub Context: `FirebaseAnalyticsServiceContext` (with `FirebaseInitServiceRoot`
   in the scene), `FacebookAnalyticsServiceContext`, `BirrAnalyticsServiceContext` (Birr Projects' own
   collection - see its card),
   or the game's own `[AllowAsSubContext]` context that plugs its own `IAnalyticsProvider` - and
   leave **AutoSetup** on each entry (Add Sub Context ticks it), or its Setup never runs and
   nothing is plugged.
4. Event names as constants in the module that logs them, and the logging as a step of that
   module's sequence. A fixed event is one bound line:
   `.ToSequence<IAnalyticsService.Commands.Log>(new AnalyticsEventVO("settings_opened"))`. An
   event with a value from the payload or the model is a game Command injecting
   `IAnalyticsService`: `_analytics.Log(new AnalyticsEventVO("level_start").With("level", level))`.
   Nothing in the Connector.
5. One `SetConsent` from wherever consent is resolved, `SetUserId` once the player is known,
   `SetUserProperty` for what the dashboards segment on - the A/B group, the player level.
6. A "Delete my data" flow binds `IAnalyticsService.Commands.ResetData`: Firebase clears the
   device's analytics data and gets a new app instance id, so the events after it no longer link
   to the old player. What the SDKs' servers already hold is not touched.
7. A game whose consent form answers after boot - MAX's flow, UMP - and that must not collect
   before it, files a copy of `CD_Analytics` with `HoldUntilConsent` on: no provider is handed an
   event, a user id or a user property until the first `SetConsent`, then the consent goes first
   and the rest follows in order. For Firebase's own events (`first_open`, `session_start`) to wait
   too, the game ships `firebase_analytics_collection_enabled=false` in its AndroidManifest and
   `FIREBASE_ANALYTICS_COLLECTION_ENABLED=NO` in Info.plist; the plug switches collection on after
   it applies the consent.
8. An event one SDK must not receive - `level_end` with `result=quit` in Birr but not in GA4 -
   is a rule in `CD_Analytics.Filters`: `Provider` (the plug's `Name`: `Firebase`, `Facebook`,
   `Birr`), `Event`, optionally `Parameter` and `Value` (compared as invariant text), and `Action`
   `Exclude` or `IncludeOnly`. No rule: every event goes everywhere. A provider with IncludeOnly
   rules receives only their matches; Exclude wins. A rule naming no plugged provider is warned
   about once at launch. Only `Log` is filtered.

## Decisions
- **A Service with a socket, not a listener.** HitNPoP's analytics module bound the signal holders
  of 27 other modules and wired them in its own Setup, so it was the one thing in the project that
  knew everything. Here events reach the module through `IAnalyticsService` from the module that
  decided them, and never through a lambda in a Connector.
- **One `IAnalyticsProvider` per SDK, plugged by a hosted context.** A provider is a class behind
  the socket and a `[AllowAsSubContext]` context that plugs it in Setup; the Root's Sub Context
  Types list is the socket strip. A ScriptableObject on the adapter or a component under the Root
  would have done the same job with a list of its own; the sub-context list already has AutoSetup,
  IsTest, a MonoScript reference that survives a rename, and a module that installs and publishes
  with its parent.
- **Providers ship under `zSubModules/` and compile only under a define.** The core references no
  SDK; each plug's assembly carries a define constraint that a version define sets for a UPM SDK
  (Firebase) and the developer sets for a `.unitypackage` one (Facebook).
- **Queue per slot, current values in the model.** Events wait per provider until that provider
  is ready, capped at 200 with the oldest dropped and the count reported once. Consent, the user
  id and the user properties are current values: a slot that becomes ready reads them at its
  flush - consent first, because Firebase wants it before the first event - and a slot already
  ready receives each change as it comes.
- **Providers plug in Setup, the service initializes in Launch.** Every Setup in the scene runs
  before any Launch, so every plug listed on the Root has plugged by then. A provider plugged
  later is initialized at once and sees events from then on.
- **A reset forgets the identity, not the consent.** `ResetData` clears the user id and the user
  properties the module would hand a provider coming up, drops every queued event, resets a Ready
  provider at once and one still coming up first at its flush. Consent stays: it is the device's
  current answer. A provider with no reset - Facebook, or a plug written before the call - keeps
  its data and logs that it does, through `IAnalyticsProvider.ResetData`'s default body.
- **Consent handed on, never resolved.** `AnalyticsConsentVO` is Google Consent Mode's four flags;
  the consent form and the ATT prompt are another module's.
- **Held until consent, by choice.** Firebase on mobile has no default consent per region:
  denied everywhere loses the first minutes of every install, granted everywhere collects in the
  EEA before the form answers. `HoldUntilConsent` waits instead - each provider queues as if it
  were still coming up, the per-slot cap and drop report included - and the first `SetConsent`
  flushes every ready provider the way one that just came up is flushed: consent, user id,
  properties, events. A second consent only re-applies itself. `ResetData` drops the held events
  like any queue. Off by default, so a game without a late form is unchanged.
- **The Firebase plug switches collection on after consent.** `SetConsent` then
  `SetAnalyticsCollectionEnabled(true)`; both persist across launches in Firebase. The manifest
  and plist entries that keep collection off until then are the game's: the plug does not write
  into the game's AndroidManifest or Info.plist. With neither entry collection is already on and
  the call changes nothing. Its `ResetData` puts both back - every consent type denied, collection
  off - because Firebase keeps them across launches and would otherwise collect on the old answer
  before the player is asked again; the next `SetConsent` switches collection on.
- **A parameter may be a Map.** `boosters {id: count}` and `rv {offer, show, reward}` travel as
  `AnalyticsParameterKind.Map` with named children - `.With(name, children)` or
  `.With(name, counts)`. A plug whose SDK takes flat events gets them through the trimmer, which
  flattens a map to one parameter per child (`rv_offer`); a plug that writes JSON keeps the nesting.
- **No `Scripts/Signals`, no `Scripts/Shared`, no event vocabulary.** The interface is the whole
  surface; the queue absorbs the only wait; a game keeps its names beside its Commands.
  `CD_Analytics` carries the settings.
- **Firebase is checked once, by `FirebaseInitModule`.** A second Firebase SDK in
  the game (Crashlytics, Messaging) runs the same check at boot, and Firebase answers a concurrent
  call with a faulted task ("Don't call other Firebase functions while CheckDependencies is
  running") rather than waiting - or, at times, with a synchronous throw from the call itself.
  Taken as final, that marked the slot Failed and dropped every event for the session. The plug
  turns the throw into a faulted task, retries every 0.5 s, up to 20 times, and calls `ready` once
  with the outcome; the slot's queue holds the events meanwhile. That retry ran beside Remote
  Config's and a game's Crashlytics gate, and the retries kept refusing each other (84 s on an
  emulator, 2026-12-03), so the check moved to `FirebaseInitModule`: run once for the app, and the
  plug waits on `IFirebaseInitService.WhenReady`.
- **Order -86.** After the two data seats, before every service that might log; not on a ten
  because every ten is taken, and only reading order depends on it.
- **Filtered per provider, before the queue.** `LogEventCommand` asks each slot's rules - taken
  from `CD_Analytics` when the provider plugs - before it sends or queues, so a filtered event
  never takes a place in the 200-event queue and each drop is one console line naming the rule.
  Rules match the event name and one top-level parameter's text, nothing more: renaming an event
  per provider and filters from Remote Config were left out (TODO 002).

## Known gaps
- The Firebase and Facebook plugs are not compiled in this project (no SDK here); both compiled
  clean in FlowIoC-local-test against the SDK DLLs on 2026-09-16. The Firebase plug first ran on a
  phone in a game's release build on 2026-11-25, which found the concurrent dependency check above;
  with the retry, the game's events and user properties reached GA4 from a release build the same
  day. The Facebook plug has not run on a phone yet.
- No timeout on a provider's Initialize: an SDK that never answers keeps its slot Initializing and
  its queue at the cap, with nothing reported after the first drop line.
- No typed helpers for purchase, ad revenue or progression events.
- No panel; the test scene's label is the one view of the slots.
- Consent is not remembered across sessions; the game's consent flow re-applies it at boot.
- Whether Firebase still logs `first_open` when collection is switched on after a first launch
  that had it off is undocumented; check it in DebugView on a device.

Version: 1.5.2

<!-- FLOWIOC:BEGIN version=1 hash=486ed2d9 | generated by Tools/FlowIoC/Module Scanner - do not edit inside this block -->
**Kind** Main · **Assemblies** Modules.Analytics
**Root** AnalyticsServiceRoot → AnalyticsServiceContext
**Services** IAnalyticsProvider, IAnalyticsService
**Sub modules** AnalyticsTestModule (Test) · BirrAnalyticsModule (Sub) · FacebookAnalyticsModule (Sub) · FirebaseAnalyticsModule (Sub)
<!-- FLOWIOC:END -->
