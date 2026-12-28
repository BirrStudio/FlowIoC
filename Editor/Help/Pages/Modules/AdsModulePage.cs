#if UNITY_EDITOR

using System.Collections.Generic;
using FlowIoC.Editor.Icons;

namespace FlowIoC.Editor.Help.Pages.Modules
{
    /// <summary>
    /// The ads module: the socket, the MAX plug with its define and its asset, the two steps and
    /// what each does to the sequence, and the setup steps that fail silently when skipped.
    /// </summary>
    internal class AdsModulePage : ModulePage
    {
        private readonly HelpImages _images = new HelpImages();

        public override string ModuleFolderName => "AdsModule";

        public override string Category => "Publishing";

        public override string Title => "Ads Module";

        public override string Subtitle => "Rewarded and interstitial ads from any module, the mediation SDK behind a plug";

        public override FlowIcon Icon => FlowIcon.Ad;

        public override IReadOnlyList<HelpTab> MoreTabs => new[]
        {
            new HelpTab("Setup", DrawSetup,
                "The Root in the boot scene, the SDK with its define and its ad units, the plug on the Root's Sub Context Types.",
                "Each step fails silently when skipped: with no plug listed every show answers NotReady "
                + "and only the result says so; with the define missing the plug is not compiled and the "
                + "Root reports a context it cannot find; with the ad units missing the plug never initializes."),
            new HelpTab("Usage", DrawUsage,
                "Show from the module that decided it - a bound step, or a Command that reads the result.",
                "The rewarded step stops the sequence on every outcome but Rewarded, so the grant behind "
                + "it needs no check; the interstitial step always releases."),
            new HelpTab("Providers", DrawProviders,
                "The socket, the shipped MAX plug, and your own in a hundred lines.",
                "A provider loads and shows what it is told, reports what happened, and decides nothing.")
        };

        public override string InstalledHint =>
            "Drop AdsServiceRoot into your boot scene, add the plug for the SDK you installed to its "
            + "Sub Context Types, file its ad units, and bind the shows as steps; the Setup tab has the steps.";

        public override string BodyHeadline =>
            "One ShowRewarded from anywhere, and the answer comes back to whoever asked.";

        public override string BodyTagline =>
            "The chest that offers a video, the level that ends on an interstitial - each is one step in the "
            + "module that decided it, and which SDK shows the ad is one entry on a Root.";

        public override void DrawBody(HelpPainter painter)
        {
            painter.Image(_images.Get("AdsTestScene.png"),
                "AdsTestScene in play with its fake provider: ready, a rewarded ad on screen for the "
                + "chest placement, and what the service announced.");

            painter.Separator();
            painter.SubHeading("What it gives you");
            painter.Bullet(
                "IAdsService: ShowRewarded and ShowInterstitial with a placement and a callback, IsReady "
                + "for a button, SetConsent, SetDoNotSell, SetAdsRemoved, SetMuted. A Service, so any module references "
                + "Modules.Ads and injects it.");
            painter.Bullet(
                "A socket: IAdsProvider, one mediation SDK. The shipped AppLovin MAX plug compiles only "
                + "when the SDK is in the project; a game's own plug is one class and one hosted context.");
            painter.Bullet(
                "The policy an SDK leaves to the app: one ad of each format kept loaded, a failed load "
                + "retried with backoff, the next ad loaded after every close, interstitials paced and "
                + "skipped once ads are removed, a show nobody answers timed out.");
            painter.Bullet(
                "One adaptive banner at the bottom of the screen: ShowBanner and HideBanner, loaded once "
                + "and kept so a second show is instant, never up while ads are removed or "
                + "CD_Ads.BannerEnabled is off, its screen rect announced while it is up.");
            painter.Bullet(
                "Nine steps a game binds: Commands.ShowRewarded (releases only when the reward was "
                + "earned), Commands.ShowInterstitial (always releases), Commands.ShowBanner, "
                + "Commands.HideBanner, Commands.SetBannerEnabled, Commands.SetConsent, "
                + "Commands.SetDoNotSell, Commands.SetAdsRemoved, Commands.Initialize.");
            painter.Bullet(
                "Outgoing signals for what the whole game cares about: ReadyChanged, Opened, Closed, "
                + "RewardGranted (the placement, once per rewarded show, at its close), Failed, RevenuePaid, "
                + "BannerChanged (loaded, visible and where it sits).");

            painter.Space();
            painter.Note(
                "The module resolves no consent. A game in the EEA runs the Consent module - with the UMP "
                + "plug, or the MAX plug over MAX's own flow - and hands the answer on. With a form that "
                + "answers Granted or Denied that is Commands.SetConsent; with a TCF form (UMP, or MAX's "
                + "flow) it is nothing, because MAX reads the TCF string and SetConsent would override it, "
                + "and the US do-not-sell choice goes alone through Commands.SetDoNotSell.");
        }

        private void DrawSetup(HelpPainter painter)
        {
            painter.SubHeading("The Root");
            painter.Bullet(
                "AdsServiceRoot into the scene the game boots from, Initialize Order -85, right behind "
                + "Analytics. CD_Ads ships filed on its adapter: InitializeOnLaunch (on), "
                + "InterstitialEnabled (on), InterstitialMinIntervalSeconds (0), CooldownAfterRewardedSeconds (0), "
                + "MaxInterstitialsPerSession (0, no cap), ShowTimeoutSeconds (10), "
                + "LateRewardWaitSeconds (0.5, how long a rewarded ad closed without its reward waits for a late one), "
                + "BannerEnabled (on).");
            painter.Image(_images.Get("AdsRootHierarchy.png"),
                "AdsServiceRoot in MainScene, in the Services band.");
            painter.Image(_images.Get("AdsRootAdapter.png"),
                "Its adapter as it ships: CD_Ads in the Scriptable Map.");

            painter.Separator();
            painter.SubHeading("The plug");
            painter.Note(
                "A plug is an entry on AdsServiceRoot's Sub Context Types: Add Sub Context > "
                + "AppLovinMaxAdsServiceContext, or your own. Leave AutoSetup on - a Root runs a "
                + "sub-context's Setup only when the entry says so, and an unticked plug never plugs. With "
                + "no entry, or an unticked one, every show answers NotReady: no provider plugged, and "
                + "nothing else complains.");
            painter.Note(
                "The MAX plug compiles only when com.applovin.mediation.ads is in the manifest (AppLovin's "
                + "scoped registry). From the .unitypackage instead, add FLOWIOC_APPLOVIN_MAX to Scripting "
                + "Define Symbols. A missing define is a missing class, and the Root reports 'Context Type "
                + "couldn't find!' at play.");
            painter.Note(
                "Create > FlowIoC > AppLovinMaxAdsModule > Data > CD_AppLovinMaxAds, fill the six ad unit "
                + "ids from the AppLovin dashboard, and file the asset in AdsServiceRoot's Shared Scriptables. "
                + "Without it the plug reports at Setup and never initializes; the SDK key itself lives in "
                + "AppLovin's Integration Manager; with the plug ticked on and that key empty, Play warns at Setup.");
            painter.Note(
                "Switching an SDK off while its key has not arrived: untick the plug's AutoSetup. Every "
                + "show then answers NotReady, nothing is reported as an error, and nothing else in the "
                + "game changes; tick it on again with the key.");
            painter.Note(
                "No SDK chosen yet: list MockAdsServiceContext instead. It answers by itself - loads land "
                + "in half a second, a show lasts one, and CD_MockAds (filed in Shared Scriptables, or the "
                + "defaults) says whether a rewarded ad is earned, dismissed or fails. It compiles in the "
                + "Editor and in a Development Build only; a release build plugs nothing. Replace the entry "
                + "with the SDK's plug when it lands - two plugs listed together are refused with an error.");

            painter.Separator();
            painter.SubHeading("Order");
            painter.Paragraph(
                "The plug plugs in Setup; the service asks it to initialize in Launch when "
                + "InitializeOnLaunch is on, or when the game binds Commands.Initialize behind its consent "
                + "step; once the SDK reports ready, both formats load and the first show can follow.");
        }

        private void DrawUsage(HelpPainter painter)
        {
            painter.SubHeading("A rewarded ad");
            painter.Code(
                "CommandBinder.Bind(_signals.Incoming.WatchAdForChest)\n"
                + "    .ToSequence<IAdsService.Commands.ShowRewarded>(ChestPlacements.CHEST)\n"
                + "    .ToSequence<GrantChestRewardCommand>();");
            painter.Note(
                "The rewarded step stops the sequence on every outcome but Rewarded - dismissed, not ready, "
                + "failed, skipped. Bind the grant after it, never before it, and put nothing after it that "
                + "must run regardless.");

            painter.Separator();
            painter.SubHeading("An interstitial");
            painter.Code(
                "CommandBinder.Bind(_signals.Incoming.LevelFinished)\n"
                + "    .ToSequence<SaveLevelResultCommand>()\n"
                + "    .ToSequence<IAdsService.Commands.ShowInterstitial>(LevelPlacements.LEVEL_END)\n"
                + "    .ToSequence<OpenLevelEndScreenCommand>();");
            painter.Paragraph(
                "The interstitial step releases on every outcome, the AdResultVO handed on: the level-end "
                + "flow goes on whether the ad showed, was skipped, or failed.");

            painter.Separator();
            painter.SubHeading("Both paths");
            painter.Code(
                "public class WatchAdForChestCommand : Command\n"
                + "{\n"
                + "    [Inject] private IAdsService _ads { get; set; }\n"
                + "    [InjectSignal] private ChestInternalSignals _signals { get; set; }\n"
                + "\n"
                + "    public override void Execute()\n"
                + "    {\n"
                + "        Retain();\n"
                + "        _ads.ShowRewarded(ChestPlacements.CHEST, result =>\n"
                + "        {\n"
                + "            if (result.IsRewarded) _signals.GrantChest.Dispatch();\n"
                + "            else _signals.ShowNoAdPopup.Dispatch(result.Reason);\n"
                + "            Release();\n"
                + "        });\n"
                + "    }\n"
                + "}");

            painter.Separator();
            painter.SubHeading("A banner while a screen is up");
            painter.Code(
                "CommandBinder.Bind(_signals.Incoming.OpenGameplay)\n"
                + "    .ToSequence<OpenGameplayScreenCommand>()\n"
                + "    .ToSequence<IAdsService.Commands.ShowBanner>(BannerPlacements.GAMEPLAY);\n"
                + "\n"
                + "CommandBinder.Bind(_signals.Incoming.CloseGameplay)\n"
                + "    .ToSequence<IAdsService.Commands.HideBanner>()\n"
                + "    .ToSequence<CloseGameplayScreenCommand>();");
            painter.Paragraph(
                "The banner loads on the first ShowBanner and stays loaded; HideBanner only takes it off "
                + "screen. A Connector carries Outgoing.BannerChanged to the screen, which lifts its HUD by "
                + "state.LiftAbove(Screen.safeArea) - how far the banner reaches above the safe area's bottom, "
                + "0 while it is not up. The rect comes from the SDK, so an adaptive height and a banner drawn "
                + "below the safe area are measured, not assumed.");
            painter.Bullet("CD_Ads.BannerEnabled is the switch at boot; Commands.SetBannerEnabled(false) turns it off for the session - a remote config flag. Off hides a banner that is up.");
            painter.Bullet("A store with no banner ad unit (CD_AppLovinMaxAds.Banner left empty) has no banner; the load is not retried.");
            painter.Bullet("Banner impressions come through the same Outgoing.RevenuePaid, with AdFormat.Banner.");

            painter.Separator();
            painter.SubHeading("The button, the audio, the revenue");
            painter.Bullet("A watch-ad button reads IsReady(AdFormat.Rewarded) when it opens and follows Outgoing.ReadyChanged while it is open.");
            painter.Bullet("A Connector carries Outgoing.Opened and Closed to the audio module's mute and unmute.");
            painter.Bullet("A Connector carries Outgoing.RevenuePaid to the module that logs analytics, whose Command builds the ad_impression event from AdRevenueVO, and to Attribution's TrackAdRevenue.");
            painter.Bullet("A Connector carries Outgoing.RewardGranted to whatever counts rewarded views - an attribution event every tenth view, say.");
            painter.Bullet("SetAdsRemoved(true) after the purchase and again at boot from the save; the module persists nothing.");
        }

        private void DrawProviders(HelpPainter painter)
        {
            painter.SubHeading("The socket");
            painter.Code(
                "public interface IAdsProvider\n"
                + "{\n"
                + "    string Name { get; }\n"
                + "    void Initialize(IAdsProviderListener listener);\n"
                + "    void Load(AdFormat format);\n"
                + "    bool IsReady(AdFormat format);\n"
                + "    void Show(AdFormat format, string placement);\n"
                + "    void SetConsent(AdsConsentVO consent);\n"
                + "    void SetMuted(bool muted);\n"
                + "    void SetDoNotSell(bool doNotSell);   // default body: logs and ignores\n"
                + "    void ShowDebugger();\n"
                + "}\n"
                + "\n"
                + "public interface IAdsProviderListener\n"
                + "{\n"
                + "    void OnInitialized(bool ready);\n"
                + "    void OnLoaded(AdFormat format);\n"
                + "    void OnLoadFailed(AdFormat format, string error);\n"
                + "    void OnDisplayed(AdFormat format);\n"
                + "    void OnDisplayFailed(AdFormat format, string error);\n"
                + "    void OnClicked(AdFormat format);\n"
                + "    void OnRewardEarned(AdRewardVO reward);   // before OnClosed, or just after\n"
                + "    void OnClosed(AdFormat format);\n"
                + "    void OnRevenuePaid(AdRevenueVO revenue);\n"
                + "}");
            painter.Paragraph(
                "A provider reports on the main thread and decides nothing. A reward reported after "
                + "Closed still counts within CD_Ads' LateRewardWaitSeconds; a plug over an SDK that needs "
                + "longer holds its Closed until the reward answer has arrived.");

            painter.Separator();
            painter.SubHeading("Your own plug");
            painter.Code(
                "[AllowAsSubContext]\n"
                + "public class MyAdsServiceContext : Context\n"
                + "{\n"
                + "    private IAdsService _ads;\n"
                + "    private MyAdsProvider _provider;\n"
                + "\n"
                + "    public override void Setup()\n"
                + "    {\n"
                + "        base.Setup();\n"
                + "        _ads = InjectionBinderCrossContext.GetInstance<IAdsService>();\n"
                + "        _provider = new MyAdsProvider();\n"
                + "        _ads.Plug(_provider);\n"
                + "    }\n"
                + "\n"
                + "    public override void DestroyContext()\n"
                + "    {\n"
                + "        _ads?.Unplug(_provider);\n"
                + "        base.DestroyContext();\n"
                + "    }\n"
                + "}");
            painter.Paragraph(
                "The test module's FakeAdsProvider is the shape: a class behind IAdsProvider, a hosted "
                + "context that plugs it, listed on AdsServiceRoot.");

            painter.Separator();
            painter.SubHeading("Shipped: AppLovin MAX");
            painter.Bullet("Assembly Modules.AppLovinMaxAds, define FLOWIOC_APPLOVIN_MAX from a version define on com.applovin.mediation.ads; references MaxSdk.Scripts.");
            painter.Bullet("CD_AppLovinMaxAds with the six ad unit ids (rewarded, interstitial, banner; Android and iOS), filed in AdsServiceRoot's Shared Scriptables.");
            painter.Bullet("Consent as SetHasUserConsent and SetDoNotSell, and Commands.SetDoNotSell as MaxSdk.SetDoNotSell alone, leaving the TCF string as MAX's flow wrote it; the age-restricted flag is the dashboard's in MAX 8.");
            painter.Bullet("In the Editor MAX shows its stub ads, so the whole callback path runs without a phone.");
        }
    }
}

#endif
