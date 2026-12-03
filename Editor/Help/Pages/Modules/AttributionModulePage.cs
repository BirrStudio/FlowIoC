#if UNITY_EDITOR

using System.Collections.Generic;
using FlowIoC.Editor.Icons;

namespace FlowIoC.Editor.Help.Pages.Modules
{
    /// <summary>
    /// The attribution module: one socket for Adjust or the mock, the events and the ad revenue
    /// queued until the SDK starts, the privacy choices handed over before it does, and the setup
    /// steps that fail silently when skipped.
    /// </summary>
    internal class AttributionModulePage : ModulePage
    {
        private readonly HelpImages _images = new HelpImages();

        public override string ModuleFolderName => "AttributionModule";

        public override string Category => "Publishing";

        public override string Title => "Attribution Module";

        public override string Subtitle => "Install attribution - events, ad revenue and privacy - to Adjust or your own SDK behind a plug";

        public override FlowIcon Icon => FlowIcon.Broadcast;

        public override IReadOnlyList<HelpTab> MoreTabs => new[]
        {
            new HelpTab("Setup", DrawSetup,
                "The Root after Ads, the plug, and the SDK told to wait for consent.",
                "Each step fails silently when skipped: with no plug listed every event queues for a "
                + "provider that never comes; with the Adjust asset missing the plug never starts; with "
                + "InitializeOnLaunch left on the SDK starts before consent is known."),
            new HelpTab("Usage", DrawUsage,
                "Events as steps, ad revenue from the Ads module, the privacy choices and Delete my data.",
                "The game keeps its own counters and decides when an event fires; the module only sends."),
            new HelpTab("Providers", DrawProviders,
                "The socket, the shipped Adjust and mock plugs, and your own.",
                "A provider sends what it is given and decides nothing; the queue and the order are the module's.")
        };

        public override string InstalledHint =>
            "Drop AttributionServiceRoot into your boot scene after Ads, list the Adjust plug (or the mock) "
            + "on it, and track events as steps; the Setup tab has the steps.";

        public override string BodyHeadline =>
            "Tell the publisher's attribution SDK what happened, without the game knowing which SDK it is.";

        public override string BodyTagline =>
            "The level reached, the tenth rewarded ad watched, what each impression paid - each is one step "
            + "in the module that decided it, queued until the SDK starts, and which SDK sends it is one "
            + "entry on a Root.";

        public override void DrawBody(HelpPainter painter)
        {
            painter.Image(_images.Get("AttributionTestScene.png"),
                "AttributionTestScene in play with the mock plug: events queued, the privacy choices handed "
                + "over before Initialize, and the device forgotten.");

            painter.Separator();
            painter.SubHeading("What it gives you");
            painter.Bullet(
                "IAttributionService: TrackEvent, TrackAdRevenue, SetThirdPartySharing, SetGoogleDma, "
                + "ForgetDevice, Initialize. A Service, so any module references Modules.Attribution and "
                + "injects it.");
            painter.Bullet(
                "A socket: IAttributionProvider, one attribution SDK. The shipped Adjust plug compiles only "
                + "when the Adjust Unity SDK is in the project; the mock runs in the Editor and a "
                + "Development Build before it is.");
            painter.Bullet(
                "A queue until the SDK starts - Adjust drops what is tracked before InitSdk - capped at "
                + "200, the oldest dropped and the count reported, flushed in order.");
            painter.Bullet(
                "Six steps a game binds: Commands.TrackEvent with the event's name, Commands.TrackAdRevenue, "
                + "Commands.SetThirdPartySharing, Commands.SetGoogleDma, Commands.ForgetDevice, "
                + "Commands.Initialize.");

            painter.Separator();
            painter.SubHeading("When it decides");
            painter.Paragraph(
                "The privacy choices are current values: handed at once to a plugged provider, whatever "
                + "its state, and to one plugged later as it plugs - a forgotten device first. Adjust "
                + "queues them before it starts and applies them at start, so a forget reaches the SDK on "
                + "the launch it was asked, even if Attribution never starts that session.");
            painter.Paragraph(
                "After ForgetDevice the queue is gone and nothing more is sent this session; the SDK "
                + "stops for the install on its own. Nothing is persisted: the game keeps its counters and "
                + "its event names.");

            painter.Separator();
            painter.SubHeading("Trying it out");
            painter.Paragraph(
                "Open AttributionTestScene and press Play. Its copy of CD_Attribution waits for "
                + "Initialize, so the events pressed first queue; the privacy buttons reach the mock at "
                + "once, Initialize flushes the queue in order, and Forget device stops every send after "
                + "it. The Flow Console's Attribution and MockAttribution channels show each step.");
        }

        private void DrawSetup(HelpPainter painter)
        {
            painter.SubHeading("The Root");
            painter.Bullet(
                "AttributionServiceRoot into the scene the game boots from, Initialize Order -84, after "
                + "Ads, whose revenue it takes. CD_Attribution ships filed on its adapter: "
                + "InitializeOnLaunch (on), TrackAdRevenue (on).");
            painter.Image(_images.Get("AttributionRootHierarchy.png"),
                "AttributionServiceRoot in MainScene, in the Services band.");
            painter.Image(_images.Get("AttributionRootAdapter.png"),
                "Its adapter as it ships: CD_Attribution in the Scriptable Map.");

            painter.Separator();
            painter.SubHeading("The plug");
            painter.Note(
                "Important: a plug is an entry on AttributionServiceRoot's Sub Context Types with "
                + "AutoSetup on - AdjustAttributionServiceContext, MockAttributionServiceContext until the "
                + "SDK is in, or your own. With none, every event queues for a provider that never comes, "
                + "and only the queue's log lines say so.");
            painter.Note(
                "The Adjust plug compiles only when com.adjust.sdk is in the manifest - "
                + "https://github.com/adjust/unity_sdk.git?path=Assets/Adjust#v5.6.0. From "
                + "Adjust_v5.6.0.unitypackage instead, add FLOWIOC_ADJUST to Scripting Define Symbols. A "
                + "missing define is a missing class, and the Root reports 'Context Type couldn't find!' at play.");
            painter.Note(
                "Important: Create > FlowIoC > AdjustAttributionModule > Data > CD_AdjustAttribution - the "
                + "Android and iOS app tokens, the release environment, on iOS the seconds Adjust waits for "
                + "the ATT answer, and one row per event: its name and the token from Adjust's dashboard. "
                + "File it in AttributionServiceRoot's Shared Scriptables. Without an app token the plug "
                + "warns at Setup and never starts; an event with no token is logged and not sent.");
            painter.Note(
                "Switching an SDK off while its token has not arrived: untick the plug's AutoSetup. Events "
                + "and revenue then queue, capped at 200, nothing is reported as an error, and nothing "
                + "else in the game changes; tick it on again with the token.");
            painter.Paragraph(
                "The Editor and a Development Build always report to Sandbox, whatever the asset says, so "
                + "testing never counts as a real install. Every Adjust call is a no-op in the Editor.");

            painter.Separator();
            painter.SubHeading("Waiting for consent");
            painter.Note(
                "Important: a game that asks for consent copies CD_Attribution, turns InitializeOnLaunch "
                + "off, files the copy in place of the shipped one, and binds "
                + "IAttributionService.Commands.Initialize on the Consent module's Outgoing.Resolved. Left "
                + "on, the SDK starts before the player has answered, and nothing reports it.");
        }

        private void DrawUsage(HelpPainter painter)
        {
            painter.SubHeading("An event");
            painter.Code(
                "CommandBinder.Bind(_signals.Incoming.LevelReached)\n"
                + "    .ToSequence<SaveLevelCommand>()\n"
                + "    .ToSequence<IAttributionService.Commands.TrackEvent>(AttributionEvents.REACH_LEVEL_10);",
                "In the module that decided it. Which Adjust token the name maps to is CD_AdjustAttribution's.");
            painter.Paragraph(
                "An event that depends on a count - the tenth rewarded ad - is a Command of the game's own "
                + "that keeps the counter and calls TrackEvent when it is due.");

            painter.Separator();
            painter.SubHeading("Ad revenue");
            painter.Code(
                "CommandBinder.Bind(_ads.Outgoing.RevenuePaid)\n"
                + "    .ToSequence<ToAttributionRevenueCommand>()   // Release(new AttributionAdRevenueVO(\"applovin_max_sdk\", r.Revenue, r.Currency, r.Network, r.UnitId, r.Placement))\n"
                + "    .ToSequence<IAttributionService.Commands.TrackAdRevenue>();",
                "In the game's Connector, which knows both modules. Skipped while CD_Attribution.TrackAdRevenue is off.");

            painter.Separator();
            painter.SubHeading("Privacy");
            painter.Bullet("SetGoogleDma(new GoogleDmaVO(eea, adPersonalization, adUserData)) for an EEA player, built from the consent answer.");
            painter.Bullet("SetThirdPartySharing(false) for the US \"Do not sell or share my personal information\" choice.");
            painter.Paragraph(
                "Both may come before the SDK starts; they reach it before InitSdk. The Publishing "
                + "Connector hands both on, from Consent's answer and Privacy's choice.");

            painter.Separator();
            painter.SubHeading("Delete my data");
            painter.Paragraph(
                "With the Privacy module installed, its deletion runs this step. A game without it binds "
                + "the steps itself:");
            painter.Code(
                "CommandBinder.Bind(_signals.Incoming.DeleteMyData)\n"
                + "    .ToSequence<IAnalyticsService.Commands.ResetData>()\n"
                + "    .ToSequence<IConsentService.Commands.Reset>()\n"
                + "    .ToSequence<IAttributionService.Commands.ForgetDevice>();",
                "Adjust's GdprForgetMe: its backend forgets the device and the SDK stops for this install. "
                + "It works before Initialize too, where a deletion recovered at boot runs.");
        }

        private void DrawProviders(HelpPainter painter)
        {
            painter.SubHeading("The socket");
            painter.Code(
                "public interface IAttributionProvider\n"
                + "{\n"
                + "    string Name { get; }\n"
                + "    void Initialize(Action<bool> ready);   // report once, on the main thread\n"
                + "    void TrackEvent(string name);\n"
                + "    void TrackAdRevenue(AttributionAdRevenueVO revenue);\n"
                + "    void SetThirdPartySharing(bool enabled);   // may come before Initialize\n"
                + "    void SetGoogleDma(GoogleDmaVO dma);          // may come before Initialize\n"
                + "    void ForgetDevice();                        // may come before Initialize\n"
                + "}",
                "Events and revenue come only once ready reported; a false report drops the queue.");

            painter.Separator();
            painter.SubHeading("The shipped plugs");
            painter.Bullet(
                "AdjustAttributionServiceContext - the Adjust Unity SDK 5.x (namespace AdjustSdk, assembly "
                + "AdjustSdk.Scripts). Adjust.InitSdk with the store's app token, events by token, "
                + "AdjustAdRevenue(source) for revenue, AdjustThirdPartySharing for do-not-sell and the "
                + "google_dma options, Adjust.GdprForgetMe for the forget.");
            painter.Bullet(
                "MockAttributionServiceContext - starts at once and logs every call; Editor and "
                + "Development Build only, so a release build plugs nothing.");

            painter.Separator();
            painter.SubHeading("Your own plug");
            painter.Code(
                "[AllowAsSubContext]\n"
                + "public class MyAttributionServiceContext : Context\n"
                + "{\n"
                + "    private IAttributionService _attribution;\n"
                + "    private MyAttributionProvider _provider;\n\n"
                + "    public override void Setup()\n"
                + "    {\n"
                + "        base.Setup();\n"
                + "        _attribution = InjectionBinderCrossContext.GetInstance<IAttributionService>();\n"
                + "        _provider = new MyAttributionProvider();\n"
                + "        _attribution.Plug(_provider);\n"
                + "    }\n\n"
                + "    public override void DestroyContext()\n"
                + "    {\n"
                + "        _attribution?.Unplug(_provider);\n"
                + "        base.DestroyContext();\n"
                + "    }\n"
                + "}",
                "One class behind the socket, one hosted context that plugs it, listed on "
                + "AttributionServiceRoot. A second plug is refused with an error: one SDK counts each install once.");
        }
    }
}

#endif
