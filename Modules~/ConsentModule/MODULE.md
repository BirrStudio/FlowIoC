# Consent

## Purpose
Asks the player for consent and, on iOS, for tracking, through one plugged provider, and
announces the answer once it is known, so a game hands it to its ad and analytics SDKs before
they start.

## Concepts
consent, GDPR, UMP, ATT, App Tracking Transparency, tracking, privacy options, privacy choices,
personalised ads, consent form, IConsentService, IConsentProvider, ConsentVO, ConsentStatus,
TrackingStatus, RD_Consent, country code, CountryCode, Your Privacy Choices, reset, Delete my data,
ICountryConsentProvider, TcfStorage

## Using it
1. `ConsentServiceRoot` into the boot scene, Initialize Order -86, ahead of Analytics and Ads.
   `CD_Consent` ships filed on it: `RequestOnLaunch`, `ReleaseConsentWithoutPlug`,
   `DevelopmentConsent`, `DevelopmentTracking`, `DevelopmentCountryCode`; `RD_Consent` ships in its Shared Scriptables.
2. Two plugs on the Root's Sub Context Types, AutoSetup on: `UmpConsentServiceContext` for the
   consent form and `AttTrackingServiceContext` for the iOS tracking prompt - see their cards - or
   your own contexts plugging an `IConsentProvider` and an `ITrackingProvider`. Until a socket
   has a plug, the Editor and a Development Build answer from `CD_Consent`.
3. With the UMP plug or one of your own, Ads waits: a copy of `CD_Ads` with `InitializeOnLaunch`
   off, filed on `AdsServiceRoot` in place of the shipped one. The MAX plug keeps the shipped
   `CD_Ads` - see step 4.
4. The hand-over is the game's Connector, because it knows both SDK modules - a sub-context in
   its ConnectorModule that hangs one sequence on `Outgoing.Resolved`. Which sequence depends on
   the form's plug, a choice the game makes once. With the Publishing Connector installed, its
   consent sub-context is this hand-over: list the one for the plug and write none of these.
   - **With the UMP plug** - the answer is `Recorded`, and the player's choices are in the IAB TCF
     string MAX and AdMob read themselves. Hand the ad SDK no consent flag: `SetConsent` would
     override the string.
     ```csharp
     CommandBinder.Bind(_consent.Outgoing.Resolved)
         .ToSequence<ToAnalyticsConsentCommand>()     // Release(new AnalyticsConsentVO(c.AnalyticsStorage, c.AdStorage, c.AdUserData, c.CanTrack))
         .ToSequence<IAnalyticsService.Commands.SetConsent>()
         .ToSequence<IAdsService.Commands.Initialize>();
     ```
   - **With a plug that answers Granted or Denied** - your own form, or the stand-ins:
     ```csharp
     CommandBinder.Bind(_consent.Outgoing.Resolved)
         .ToSequence<ToAdsConsentCommand>()           // Release(new AdsConsentVO(consent.CanPersonalise))
         .ToSequence<IAdsService.Commands.SetConsent>()
         .ToSequence<ToAnalyticsConsentCommand>()     // Release(new AnalyticsConsentVO(c.AnalyticsStorage, c.AdStorage, c.AdUserData, c.CanTrack))
         .ToSequence<IAnalyticsService.Commands.SetConsent>()
         .ToSequence<IAdsService.Commands.Initialize>();
     ```
   - **With the MAX plug** (`MaxConsentServiceContext`, see its card) - MAX shows UMP and, on iOS,
     ATT inside its own initialization, so the order turns round: **Ads initializes first** - the
     shipped `CD_Ads`, `InitializeOnLaunch` on, not the copy of step 3 - and Consent resolves once
     MAX is up. Leave `InitializeOnLaunch` off here and the two wait on each other: consent waits
     for MAX, MAX for consent, and the boot hangs with only the plug's warning to say why. The
     sequence hands Ads nothing - no `SetConsent`, no `Initialize`:
     ```csharp
     CommandBinder.Bind(_consent.Outgoing.Resolved)
         .ToSequence<ToAnalyticsConsentCommand>()
         .ToSequence<IAnalyticsService.Commands.SetConsent>()
         .ToSequence<IAttributionService.Commands.Initialize>();
     ```
   The `To...` steps only translate the payload, and the analytics one is the same line in both:
   `ConsentVO`'s readings are Google consent mode's flags, read from the TCF purposes for a UMP
   answer and from Granted or Denied otherwise. `ad_personalization` takes `CanTrack`, not
   `AdPersonalization`, so an iOS player who refused the ATT prompt is not profiled; the four
   readings carry consent alone, and only `CanTrack` adds the prompt's answer. `Initialize` a second time - after the
   privacy options answer - is logged and ignored.
5. A settings screen's privacy button binds `IConsentService.Commands.ShowPrivacyOptions`, and
   shows itself only when `RD_Consent.Current.PrivacyOptionsRequired` is set. The US "Your Privacy
   Choices" button is the Privacy module's - see its card. The country it reads is
   `RD_Consent.Current.CountryCode`, reported by a plug that knows it (MAX), and by the stand-in
   from `CD_Consent.DevelopmentCountryCode`.
6. A "Delete my data" flow binds `IConsentService.Commands.Reset` - the Privacy module's deletion
   does, when it is installed: the plug forgets the stored answer, `RD_Consent` is unresolved again, and the next launch asks like a first install.
7. **Off until the key arrives** - while the consent SDK's key is missing, the plug's AutoSetup on
   the Root's Sub Context Types stays unticked; tick it on with the key. The Editor and a Development Build then
   answer from `CD_Consent`'s development values; a release build answers
   `ReleaseConsentWithoutPlug` - set it to `NotRequired` in the game's `CD_Consent` while the plug is
   off, back to `Denied` with the key. Nothing else in the game changes.

## Decisions
- **Two sockets, one plug each.** The consent form and the tracking prompt come from different
  SDKs, so each has its own interface; a second plug on either is refused with an error. The
  module owns the order - form, tracking prompt, publish - and the plugs own the SDK calls.
- **A TCF answer is `Recorded`, with its purposes.** UMP tells only that the form was answered;
  the choices are in the TCF string. Reporting `Granted` would hand MAX a consent the player may
  have refused, so the ad SDKs read the string themselves. The plug reads `IABTCF_PurposeConsents`
  back (`ITcfConsentProvider`) and `ConsentVO` maps it the way Google consent mode does:
  `AdStorage` purpose 1, `AdUserData` purposes 1 and 7, `AdPersonalization` purposes 3 and 4.
  TCF has no analytics purpose, so `AnalyticsStorage` follows purpose 1.
- **No plug in a release build answers `ReleaseConsentWithoutPlug`, with a plain log line.** It
  ships as `Denied`, so a store build never uses personal data because a plug was forgotten, and
  ads still run, non-personalised - analytics stays off too. An empty socket is also how a plug is
  switched off on purpose, so it is not an error: a build made while the consent SDK's key has not
  arrived sets `NotRequired` in its own `CD_Consent` and stays measured. The Editor and a
  Development Build plug a stand-in that answers from `CD_Consent`. A missing tracking plug is
  logged on iOS only, the one platform with a prompt, and tracking is then Denied - for the same
  reason: unticking the MAX plug empties both sockets.
- **No timeout and no failure answer for a plug that is ticked on.** A plug with a wrong or missing
  key fails loudly and the boot waits; the MAX plug warns at Play when AppLovin's SDK key is empty.
  The fix is the key, or switching the plug off.
- **Knows no other module.** The answer goes out as `ConsentVO` with Google consent mode's four
  flags plus `CanPersonalise` and `CanTrack`; building each SDK's own value object is the
  Connector's translation, so Consent installs without Ads or Analytics.
- **Announced and filed.** `Outgoing.Resolved` is for the Connector, wired before Launch;
  `RD_Consent` is for a module that reads later. Resolved goes out again after the privacy
  options answer.
- **A provider that throws counts as Denied; a second answer is ignored.** The form itself is
  waited on without a bound (`[LongRetain]`): a player may leave it up.
- **Nothing persisted.** The SDKs remember the answer; the module asks them every boot.
- **Reset forgets the SDK's answer too, through UMP's own reset.** The TCF answer lives where the
  form wrote it - the app's default SharedPreferences on Android, `NSUserDefaults` on iOS - not in
  PlayerPrefs, so `PlayerPrefs.DeleteAll` leaves it. The UMP plug calls GMA's
  `ConsentInformation.Reset()`; the MAX plug, which has no GMA reference, calls Google UMP's `reset`
  through `TcfStorage` (an iOS `.mm` that finds UMP at run time so a build without it still links).
  Both then remove every `IABTCF_` and `IABGPP_` key through `TcfStorage`. Google documents `reset` for testing; it is
  the one call that makes UMP ask again like a first install, which is what "Delete my data"
  needs. The ATT answer is the system's and no app can reset it. `IConsentProvider.Reset` has a
  default body, so a plug written before it keeps compiling; it logs that it keeps its answer,
  and the module forgets its own regardless.
- **The country is the plug's to report.** `ICountryConsentProvider` beside `ITcfConsentProvider`:
  a plug that knows it says so, and `ConsentVO.CountryCode` stays empty otherwise.

## Known gaps
- No CCPA do-not-sell answer of its own and no COPPA age flag: the US choice is the Privacy
  module's, and the age flag is left to the game.
- `TcfStorage`'s Android and iOS halves have not run on a device yet.

Version: 1.1.3

<!-- FLOWIOC:BEGIN version=1 hash=2b8f1e89 | generated by Tools/FlowIoC/Module Scanner - do not edit inside this block -->
**Kind** Main · **Assemblies** Modules.Consent, Modules.Consent.Shared, Modules.Consent.Signals
**Root** ConsentServiceRoot → ConsentServiceContext
**Outgoing** Resolved(ConsentVO)
**Publishes** ConsentStatus, ConsentVO, RD_Consent, TrackingStatus
**Services** IConsentProvider, IConsentService, ICountryConsentProvider, ITcfConsentProvider, ITrackingProvider
**Sub modules** AttTrackingModule (Sub) · ConsentTestModule (Test) · MaxConsentModule (Sub) · UmpConsentModule (Sub)
<!-- FLOWIOC:END -->
