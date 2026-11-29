# Ads

## Purpose
Shows a rewarded or an interstitial ad on request, from any module, and answers whoever asked -
rewarded, dismissed, not ready, failed, skipped - without the game knowing which ad SDK is doing
the showing. The mediation SDK is a plug on `AdsServiceRoot`; the module owns the policy the SDK
leaves to the app.

## Concepts
ads, rewarded, rewarded video, interstitial, placement, mediation, AppLovin, MAX, provider, plug,
socket, ad unit, load, retry, backoff, reward, reward granted, dismissed, no ads, remove ads, consent, GDPR, CCPA, do not sell,
COPPA, revenue, ad_impression, IAdsService, IAdsProvider, IAdsProviderListener, AdResultVO,
AdOutcome, AdsSignals

## Using it
1. `AdsServiceRoot` into the boot scene, Initialize Order -84. `CD_Ads` ships filed on it:
   `InitializeOnLaunch`, `InterstitialEnabled`, `InterstitialMinIntervalSeconds`,
   `CooldownAfterRewardedSeconds`, `MaxInterstitialsPerSession`, `ShowTimeoutSeconds`.
2. One plug on the Root's Sub Context Types, AutoSetup on: `AppLovinMaxAdsServiceContext`
   (with its own asset filed in Shared Scriptables - see its card), `MockAdsServiceContext`
   until the SDK is chosen (Editor and Development Build only), or your own
   `[AllowAsSubContext]` context that plugs your own `IAdsProvider`.
3. Bind the shows as steps of the module that decided them:
   `.ToSequence<IAdsService.Commands.ShowRewarded>("chest").ToSequence<GrantChestCommand>()` -
   the grant runs only when the reward was earned; and
   `.ToSequence<IAdsService.Commands.ShowInterstitial>("level_end").ToSequence<OpenLevelEndScreenCommand>()` -
   the flow goes on whatever happened. A Command that needs both paths injects `IAdsService` and
   reads the `AdResultVO` in its callback.
4. A watch-ad button reads `IsReady(AdFormat.Rewarded)` and follows `Outgoing.ReadyChanged`.
5. A Connector carries `Outgoing.Opened` / `Closed` to the audio module, `Outgoing.RevenuePaid`
   to the module that logs analytics or attribution, and `Outgoing.RewardGranted` (the placement)
   to whatever counts rewarded views.
6. `SetAdsRemoved(true)` after the purchase and at boot from the save; `SetMuted` beside the sound
   toggle. Consent depends on the form: with a form that answers Granted or Denied, `SetConsent`;
   with a TCF form - the UMP plug or MAX's own flow - nothing, because MAX reads the TCF string and
   `SetConsent` would override it, and the US do-not-sell choice goes alone through
   `IAdsService.Commands.SetDoNotSell`.
7. **Off until the key arrives** - while the ad SDK's key is missing, the plug's AutoSetup on
   the Root's Sub Context Types stays unticked; tick it on with the key. With no plug every show
   answers `NotReady` and nothing else in the game changes; list `MockAdsServiceContext`
   meanwhile for the Editor and a Development Build.

## Decisions
- **A socket, one plug.** A mediation SDK is one; a second `Plug` is refused with an error.
- **The module owns the policy, the plug owns the SDK calls**: one ad of each format kept loaded,
  a failed load retried at 2, 4, 8, 16, 32, 64 seconds and then every 64, the next ad loaded after
  every close, interstitials skipped once ads are removed, switched off, capped per session or
  inside either cooldown - after the last interstitial and after a rewarded ad - each with its
  reason on the `Skipped` answer, a show nobody answers in
  `ShowTimeoutSeconds` failed.
- **The answer goes to the asker.** The rewarded step releases only on `Rewarded` and stops
  otherwise; the interstitial step releases on every outcome with the result handed on.
- **Outgoing only.** `ReadyChanged`, `Opened`, `Closed`, `RewardGranted`, `Failed`,
  `RevenuePaid`; there is no Incoming, because the way into a Service is its interface.
- **`RewardGranted` goes out at the close, once per show.** The SDK's reward callback only marks
  the show; the close decides the outcome, so the announcement and the rewarded step's answer
  always agree, whatever order the SDK sends its callbacks in.
- **Consent is handed on, never resolved.** Three flags, applied before the SDK initializes when
  known, at once when it changes. Do-not-sell has a call of its own, applied the same way, for
  the TCF case where consent must not be touched. `IAdsProvider.SetDoNotSell` has a default body,
  so a plug written before it keeps compiling and logs that it ignores the choice.
- **Nothing persisted.** Ads removed, consent and muted are re-applied by the game at boot.

## Known gaps
- No banner; `AdFormat` leaves `2` for it.
- No ATT prompt and no UMP form here; MAX's own consent flow or the Consent module asks,
  and the game's Connector hands the answer to `IAdsService.Commands.SetConsent`.
- No `SetUserId` for reward validation; no typed ad-revenue event.
- One SDK plug shipped (MAX) beside the mock; LevelPlay, AdMob and Unity Ads fit behind
  `IAdsProvider` in about 120 lines.
- A `Displayed` with no `Closed` holds the show for ever; nothing shipped does that.
- No panel: the Device Debugger's Ads rows are the buttons.

Version: 1.3.2

<!-- FLOWIOC:BEGIN version=1 hash=1c30e528 | generated by Tools/FlowIoC/Module Scanner - do not edit inside this block -->
**Kind** Main · **Assemblies** Modules.Ads, Modules.Ads.Shared, Modules.Ads.Signals
**Root** AdsServiceRoot → AdsServiceContext
**Outgoing** Closed(AdFormat, string) · Failed(AdFormat, string, string) · Opened(AdFormat, string) · ReadyChanged(AdFormat, bool) · RevenuePaid(AdRevenueVO) · RewardGranted(string)
**Publishes** AdFormat, AdRevenueVO
**Services** IAdsProvider, IAdsProviderListener, IAdsService
**Sub modules** AdsTestModule (Test) · AppLovinMaxAdsModule (Sub) · MockAdsModule (Sub)
<!-- FLOWIOC:END -->
