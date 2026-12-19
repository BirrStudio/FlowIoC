#if UNITY_EDITOR

using System.Collections.Generic;
using FlowIoC.Editor.Icons;

namespace FlowIoC.Editor.Help.Pages.Modules
{
    /// <summary>
    /// The analytics module: the socket, the two shipped plugs and their defines, and the three
    /// setup steps that fail silently when skipped.
    /// </summary>
    internal class AnalyticsModulePage : ModulePage
    {
        private readonly HelpImages _images = new HelpImages();

        public override string ModuleFolderName => "AnalyticsModule";

        public override string Category => "Publishing";

        public override string Title => "Analytics Module";

        public override string Subtitle => "One Log call from anywhere, every plugged SDK behind it - Firebase, Facebook, or your own";

        public override FlowIcon Icon => FlowIcon.Chart;

        public override IReadOnlyList<HelpTab> MoreTabs => new[]
        {
            new HelpTab("Setup", DrawSetup,
                "The Root in the boot scene, the SDKs with their defines, the plugs on the Root's Sub Context Types.",
                "Each step fails silently when skipped: with no plug listed an event goes nowhere and "
                + "only a plain log says so; with the define missing the plug is not compiled and the "
                + "Root reports a context it cannot find; with the SDK's own setup missing the SDK "
                + "reports what it will."),
            new HelpTab("Usage", DrawUsage,
                "Log from the module that decided the event - a bound step for a fixed one, a Command for one built from state.",
                "Nothing in the Connector. The flow reads from the module's Context, and the Connector "
                + "keeps carrying announcements to orders."),
            new HelpTab("Providers", DrawProviders,
                "The socket, the two shipped plugs, and your own in thirty lines.",
                "A provider sends what it is given, the way its SDK wants it, and decides nothing.")
        };

        public override string InstalledHint =>
            "Drop AnalyticsServiceRoot into your boot scene, add the plugs you have SDKs for to its "
            + "Sub Context Types, and log from a Command; the Setup tab has the steps.";

        public override string BodyHeadline =>
            "An event logged once reaches every SDK that is plugged in.";

        public override string BodyTagline =>
            "The level that started, the screen that opened, the purchase that went through - each is "
            + "one Log call in the module that decided it, and which SDKs receive it is a list on a Root.";

        public override void DrawBody(HelpPainter painter)
        {
            painter.Image(_images.Get("AnalyticsTestScene.png"),
                "AnalyticsTestScene in play: two events and a user property logged, and the recording "
                + "plug showing what reached it.");

            painter.Separator();
            painter.SubHeading("What it gives you");
            painter.Bullet(
                "IAnalyticsService: Log an event of a name and parameters, set a user property, set the "
                + "user id, hand consent on. A Service, so any module references Modules.Analytics and "
                + "injects it.");
            painter.Bullet(
                "A socket: IAnalyticsProvider, one per SDK. The shipped Firebase and Facebook plugs "
                + "compile only when their SDK is in the project; a game's own plug is one class and "
                + "one hosted context.");
            painter.Bullet(
                "A queue per plug until its SDK reports ready - capped at 200, the oldest dropped and "
                + "the count reported - and the current consent, user id and properties applied at that "
                + "moment, consent first.");
            painter.Bullet(
                "Four steps a game binds: Commands.Log with a fixed event, Commands.SetUserProperty, "
                + "Commands.SetConsent after the step that resolved it, and Commands.ResetData for a "
                + "\"Delete my data\" flow.");
            painter.Bullet(
                "Every event, plug and state change on the module's channel, so a flow reads in the Flow "
                + "Console with no SDK at all.");

            painter.Space();
            painter.Note(
                "The module resolves no consent. A game in the EEA needs a consent flow of its own and "
                + "one SetConsent call; until then each SDK runs with its own default - unless "
                + "CD_Analytics.HoldUntilConsent holds everything until that call (the Setup tab).");
        }

        private void DrawSetup(HelpPainter painter)
        {
            painter.SubHeading("The Root");
            painter.Bullet("AnalyticsServiceRoot into the scene the game boots from, Initialize Order -86. CD_Analytics ships filed on its adapter: HoldUntilConsent (off), no Filters.");
            painter.Image(_images.Get("AnalyticsRootHierarchy.png"),
                "The Root in the scene, beside the other Roots; the test scene shown.");
            painter.Image(_images.Get("AnalyticsRootAdapter.png"),
                "Its adapter as it ships: CD_Analytics in the Scriptable Map.");

            painter.Separator();
            painter.SubHeading("The plugs");
            painter.Image(_images.Get("AnalyticsRootInspector.png"),
                "The Root inspector: Initialize Order -86, and under Sub Contexts the two shipped plugs listed, "
                + "AutoSetup ticked on each.");
            painter.Note(
                "A plug is an entry on AnalyticsServiceRoot's Sub Context Types: Add Sub Context > "
                + "FirebaseAnalyticsServiceContext, FacebookAnalyticsServiceContext, or your own. Add Sub "
                + "Context ticks AutoSetup on the entry; leave it on - a Root runs a sub-context's Setup only "
                + "when the entry says so, and an unticked plug never plugs. With no entry, or an unticked one, nothing "
                + "is plugged; the first event logs 'no provider plugged' and nothing else complains.");
            painter.Note(
                "The Firebase plug compiles only when com.google.firebase.analytics is in the manifest "
                + "(the SDK's tgz). From the .unitypackage instead, add FLOWIOC_FIREBASE_ANALYTICS to "
                + "Scripting Define Symbols. The Facebook SDK is always a .unitypackage: add "
                + "FLOWIOC_FACEBOOK_SDK. A missing define is a missing class, and the Root reports "
                + "'Context Type couldn't find!' at play.");
            painter.Note(
                "Important: the Firebase plug waits on FirebaseInitServiceRoot, from the Firebase Init module, "
                + "which checks Firebase once for the whole app. Without that Root in the scene the plug logs "
                + "'IFirebaseInitService is not bound' in Setup and is not plugged, so nothing reaches Firebase.");
            painter.Note(
                "The SDKs' own setup is theirs: google-services.json and GoogleService-Info.plist for "
                + "Firebase, the App ID in FacebookSettings for Facebook. The module cannot see whether "
                + "they are there; the SDK reports what it will at initialize.");

            painter.Separator();
            painter.SubHeading("Waiting for consent");
            painter.Paragraph(
                "A game whose consent form answers after boot - MAX's flow, UMP - files a copy of "
                + "CD_Analytics with HoldUntilConsent on. No plug is handed an event, a user id or a user "
                + "property until the first SetConsent; then each gets the consent first and the rest in "
                + "order, capped at 200 events a plug. A later SetConsent only re-applies itself.");
            painter.Note(
                "Important: HoldUntilConsent holds the module's calls, not Firebase's own events. For "
                + "first_open and session_start to wait too, ship firebase_analytics_collection_enabled=false "
                + "in the AndroidManifest and FIREBASE_ANALYTICS_COLLECTION_ENABLED=NO in Info.plist; the "
                + "plug switches collection on right after it applies the consent. Without those two "
                + "entries Firebase collects from the first launch, and nothing reports it.");

            painter.Separator();
            painter.SubHeading("Which events each plug receives");
            painter.Paragraph(
                "Every event goes to every plug until CD_Analytics' Filters say otherwise. A rule names a "
                + "plug by its Name (Firebase, Facebook, Birr, or your own plug's), an event, and optionally "
                + "a parameter and its value; an empty Parameter matches every event of that name. A value "
                + "is compared as text in its invariant form: quit, 3, 1.5, true.");
            painter.Bullet("Exclude: a matching event does not go to that plug.");
            painter.Bullet("IncludeOnly: once a plug has one, only events matching one of its IncludeOnly rules go to it.");
            painter.Bullet("Exclude wins over IncludeOnly. Plugs a rule does not name are untouched.");
            painter.Code(
                "Provider: Firebase   Event: level_end   Parameter: result   Value: quit   Action: Exclude",
                "level_end with result=quit reaches Birr but not GA4.");
            painter.Paragraph(
                "A filtered event never enters a plug's queue, and each one is a line in the Flow Console "
                + "naming the plug and the rule. Only Log is filtered: the user id, user properties, "
                + "consent and ResetData reach every plug.");
            painter.Note(
                "Important: a rule whose Provider matches no plugged plug filters nothing - a typo such as "
                + "FireBase lets every event through. The module warns once at launch, listing the plugs it "
                + "has; check the console after adding a rule.");

            painter.Separator();
            painter.SubHeading("Order");
            painter.Paragraph(
                "Plugs plug in Setup; the service asks them to initialize in Launch; events logged from "
                + "any Launch on queue until the SDK answers. A plug added later - a game's own, from a "
                + "later Root - is initialized at once and sees events from then on.");
        }

        private void DrawUsage(HelpPainter painter)
        {
            painter.SubHeading("A fixed event");
            painter.Code(
                "CommandBinder.Bind(_signals.Incoming.OpenSettings)\n"
                + "    .ToSequence<OpenSettingsScreenCommand>()\n"
                + "    .ToSequence<IAnalyticsService.Commands.Log>(new AnalyticsEventVO(\"settings_opened\"));",
                "In the module that owns the screen. The flow reads there: open, then log.");

            painter.Separator();
            painter.SubHeading("An event built from state");
            painter.Code(
                "[Inject] private IAnalyticsService _analytics { get; set; }\n"
                + "[Inject] private IMatchModel       _match     { get; set; }\n\n"
                + "public override void Execute() =>\n"
                + "    _analytics.Log(new AnalyticsEventVO(\"level_start\")\n"
                + "        .With(\"level\", _match.Level)\n"
                + "        .With(\"mode\", _match.Mode.ToString())\n"
                + "        .With(\"attempt\", _match.Attempt));",
                "A Command of the game's own, bound after the step that decided it. Names as constants beside it.");

            painter.Separator();
            painter.SubHeading("Who the player is");
            painter.Code(
                "_analytics.SetUserId(profile.Id);\n"
                + "_analytics.SetUserProperty(\"ab_group\", group);\n\n"
                + ".ToSequence<ResolveConsentCommand>()\n"
                + ".ToSequence<IAnalyticsService.Commands.SetConsent>()",
                "Current values: a plug that comes up later receives them at its flush, consent first.");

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
                "Firebase clears the device's analytics data and gets a new app instance id, its stored "
                + "consent goes back to denied and collection off until the next SetConsent; the module "
                + "forgets the user id, the user properties and every queued event.");
            painter.Paragraph(
                "What the SDKs' servers already hold is not touched. A plug with no reset - Facebook, or one "
                + "written before the call - keeps its data and logs that it does.");
        }

        private void DrawProviders(HelpPainter painter)
        {
            painter.SubHeading("The socket");
            painter.Code(
                "public interface IAnalyticsProvider\n"
                + "{\n"
                + "    string Name { get; }\n"
                + "    void Initialize(Action<bool> ready);   // report once, on the main thread\n"
                + "    void Log(AnalyticsEventVO analyticsEvent);\n"
                + "    void SetUserProperty(string name, string value);\n"
                + "    void SetUserId(string userId);\n"
                + "    void SetConsent(AnalyticsConsentVO consent);\n"
                + "    void ResetData();   // default body: logs that the data stays\n"
                + "}",
                "Until ready reports, the service queues for the plug; a false report drops the queue.");

            painter.Separator();
            painter.SubHeading("Your own plug");
            painter.Code(
                "[AllowAsSubContext]\n"
                + "public class MyAnalyticsServiceContext : Context\n"
                + "{\n"
                + "    private IAnalyticsService _analytics;\n"
                + "    private MyAnalyticsProvider _provider;\n\n"
                + "    public override void Setup()\n"
                + "    {\n"
                + "        base.Setup();\n"
                + "        _analytics = InjectionBinderCrossContext.GetInstance<IAnalyticsService>();\n"
                + "        _provider  = new MyAnalyticsProvider();\n"
                + "        _analytics.Plug(_provider);\n"
                + "    }\n\n"
                + "    public override void DestroyContext()\n"
                + "    {\n"
                + "        _analytics?.Unplug(_provider);\n"
                + "        base.DestroyContext();\n"
                + "    }\n"
                + "}",
                "One class behind the socket, one hosted context that plugs it, listed on AnalyticsServiceRoot. "
                + "The test module's RecordingAnalyticsProvider is the worked example.");

            painter.Separator();
            painter.SubHeading("The shipped plugs");
            painter.Table(new[] {"Plug", "Assembly", "Define", "Set by"},
                new[]
                {
                    "Firebase Analytics", "Modules.FirebaseAnalytics", "FLOWIOC_FIREBASE_ANALYTICS",
                    "a version define on com.google.firebase.analytics; by hand for the .unitypackage"
                },
                new[] {"Facebook App Events", "Modules.FacebookAnalytics", "FLOWIOC_FACEBOOK_SDK", "by hand in Scripting Define Symbols"});
            painter.Paragraph(
                "Both cut an event to 40 / 40 / 100 / 25 - name, parameter name, string value, parameter "
                + "count - and warn with the event's name when they had to, so the name gets fixed rather "
                + "than the SDK silently rejecting it. Bool travels as 1 / 0. Facebook has no user "
                + "properties and says so once.");
        }
    }
}

#endif