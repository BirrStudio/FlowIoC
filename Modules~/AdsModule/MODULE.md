# Ads

## Purpose
Shows a rewarded or an interstitial ad on request, from any module, and answers whoever asked -
rewarded, dismissed, not ready, failed, skipped - without the game knowing which ad SDK is doing
the showing - and keeps one adaptive banner at the bottom of the screen while the game wants it,
announcing where it sits. The mediation SDK is a plug on `AdsServiceRoot`; the module owns the
policy the SDK leaves to the app.

## Concepts
ads, rewarded, rewarded video, interstitial, placement, mediation, AppLovin, MAX, provider, plug,
socket, ad unit, load, retry, backoff, reward, reward granted, dismissed, no ads, remove ads, consent, GDPR, CCPA, do not sell,
COPPA, revenue, ad_impression, IAdsService, IAdsProvider, IAdsProviderListener, AdResultVO,
AdOutcome, AdsSignals, banner, adaptive banner, bottom banner, BannerChanged, BannerStateVO,
LiftAbove, safe area, HUD lift, BannerEnabled

## Using it
1. `AdsServiceRoot` into the boot scene, Initialize Order -85. `CD_Ads` ships filed on it:
   `InitializeOnLaunch`, `InterstitialEnabled`, `InterstitialMinIntervalSeconds`,
   `CooldownAfterRewardedSeconds`, `MaxInterstitialsPerSession`, `ShowTimeoutSeconds`,
   `LateRewardWaitSeconds`, `BannerEnabled`.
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

8. **The banner** is wanted by the screen that shows it: its open sequence binds
   `.ToSequence<IAdsService.Commands.ShowBanner>("gameplay")`, its close sequence
   `.ToSequence<IAdsService.Commands.HideBanner>()`. The game lifts its HUD while the banner is
   up by following `Outgoing.BannerChanged` through a Connector to the screen's own holder and
   reading `state.LiftAbove(Screen.safeArea)` (or `HeightPixels`) - both 0 while it is not up.
   `CD_Ads.BannerEnabled` is the switch at boot; `IAdsService.Commands.SetBannerEnabled` or
   `SetBannerEnabled` changes it for the session, from a remote flag. The plug needs a banner ad
   unit for the store (MAX: `CD_AppLovinMaxAds.Banner`); without one there is no banner there.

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
- **`RewardGranted` goes out at the close, once per show, before `Closed`.** The SDK's reward
  callback only marks the show; the close decides the outcome, so the announcement and the
  rewarded step's answer always agree. Whoever hears `Closed` already knows whether the ad paid
  out; the asker is answered after both. A reward reported while no rewarded ad is in progress is
  ignored.
- **A late reward is waited for, briefly.** No SDK promises the reward before the close, so a
  rewarded ad closed without one waits `LateRewardWaitSeconds` (0.5) before it is `Dismissed`; the
  reward ends the wait as it arrives. `Closed` waits too, because it says whether the ad paid
  out: a game muted or paused for the ad stays so that much longer after an early close, and a
  show asked meanwhile is `NotReady`. The log says how late each late reward came. 0 turns it off.
- **Consent is handed on, never resolved.** Three flags, applied before the SDK initializes when
  known, at once when it changes. Do-not-sell has a call of its own, applied the same way, for
  the TCF case where consent must not be touched. `IAdsProvider.SetDoNotSell` has a default body,
  so a plug written before it keeps compiling and logs that it ignores the choice.
- **One banner, kept.** Created and loaded on the first `ShowBanner`, never destroyed: a hide
  takes it off screen and the next show is instant; MAX refreshes it by itself. One Command,
  `ApplyBannerCommand`, decides after every change that bears on it - wanted, `BannerEnabled`,
  ads removed, loaded, moved - and `BannerChanged` goes out only when what the game would see
  differs. A banner is not a full-screen show: `ShowAdCommand` refuses `AdFormat.Banner`.
- **The banner's rect comes from the SDK.** Screen pixels with the origin at the bottom left, so a
  game measures how far above the safe area it reaches rather than assuming a height; MAX places
  it below the safe area on Android. A load failing with `AdsErrors.NoAdUnitId` - a store with no
  banner id - is not retried; the slot stays `Unavailable` until the plug is plugged again.
- **Nothing persisted.** Ads removed, consent and muted are re-applied by the game at boot.

## Known gaps
- The MAX banner's layout unit (pixels or points) is read off its width - its docs leave it open;
  the first device run logs MAX's raw layout once, which settles it. Not yet run on a phone.
- No MREC, top banner or collapsible banner.
- No ATT prompt and no UMP form here; MAX's own consent flow or the Consent module asks,
  and the game's Connector hands the answer to `IAdsService.Commands.SetConsent`.
- No `SetUserId` for reward validation; no typed ad-revenue event.
- One SDK plug shipped (MAX) beside the mock; LevelPlay, AdMob and Unity Ads fit behind
  `IAdsProvider` in about 120 lines.
- A `Displayed` with no `Closed` holds the show for ever; nothing shipped does that.
- No panel: the Device Debugger's Ads rows are the buttons.

Version: 1.5.0

<!-- FLOWIOC:BEGIN version=1 hash=c5cc79b2 | generated by Tools/FlowIoC/Module Scanner - do not edit inside this block -->
**Kind** Main · **Assemblies** Modules.Ads, Modules.Ads.Shared, Modules.Ads.Signals
**Root** AdsServiceRoot → AdsServiceContext
**Outgoing** BannerChanged(BannerStateVO) · Closed(AdFormat, string) · Failed(AdFormat, string, string) · Opened(AdFormat, string) · ReadyChanged(AdFormat, bool) · RevenuePaid(AdRevenueVO) · RewardGranted(string)
**Publishes** AdFormat, AdRevenueVO, BannerStateVO
**Services** IAdsProvider, IAdsProviderListener, IAdsService
**Sub modules** AdsTestModule (Test) · AppLovinMaxAdsModule (Sub) · MockAdsModule (Sub)
<!-- FLOWIOC:END -->
