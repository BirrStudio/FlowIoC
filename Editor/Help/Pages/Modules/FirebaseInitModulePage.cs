#if UNITY_EDITOR

using System.Collections.Generic;
using FlowIoC.Editor.Icons;

namespace FlowIoC.Editor.Help.Pages.Modules
{
    /// <summary>
    /// The Firebase init module: one dependency check for the app, the Root the Firebase plugs need,
    /// and the wait a game's own Firebase code puts in front of its calls.
    /// </summary>
    internal class FirebaseInitModulePage : ModulePage
    {
        private readonly HelpImages _images = new HelpImages();

        public override string ModuleFolderName => "FirebaseInitModule";

        public override string Category => "Publishing";

        public override string Title => "Firebase Init Module";

        public override string Subtitle => "Firebase checked once for the whole app, and every Firebase user told when it is ready";

        public override FlowIcon Icon => FlowIcon.Plug;

        public override IReadOnlyList<HelpTab> MoreTabs => new[]
        {
            new HelpTab("Setup", DrawSetup,
                "Put the Root in the boot scene; the Firebase plugs of Analytics and Remote Config wait on it.",
                "Firebase's own setup stays Firebase's: the app package and the platform config files. "
                + "Without the SDK the module still compiles and answers that Firebase is not available."),
            new HelpTab("Usage", DrawUsage,
                "Firebase code of the game's own waits on WhenReady and runs no dependency check itself.",
                "Messaging, anything of the game's own that calls Firebase: one WhenReady in front of it.")
        };

        public override string InstalledHint =>
            "Drop FirebaseInitServiceRoot into your boot scene; the Firebase plugs of Analytics and Remote "
            + "Config wait on it. The Setup tab has the steps.";

        public override string BodyHeadline =>
            "Firebase is checked once, and everything that uses it waits for that one answer.";

        public override string BodyTagline =>
            "Firebase refuses a dependency check while another one runs. Analytics, Remote Config and a "
            + "crash reporter each checking at boot kept refusing each other for over a minute on a slow "
            + "device; with one check, each is told as soon as Firebase is ready.";

        public override void DrawBody(HelpPainter painter)
        {
            painter.SubHeading("What it gives you");
            painter.Bullet(
                "IFirebaseInitService.WhenReady(ready): answered once, on the main thread - true when Firebase "
                + "is available, false when it is not. Asked after the check is over, it answers at once.");
            painter.Bullet(
                "Readiness: Unknown, Checking, Available or Unavailable, for a debug row or a decision that "
                + "cannot wait.");
            painter.Bullet(
                "The one call to FirebaseApp.CheckAndFixDependenciesAsync in the app, started at Launch. A "
                + "refused attempt is asked again every half second, up to 20 times.");

            painter.Separator();
            painter.SubHeading("Who waits on it");
            painter.Bullet("The Firebase plug of the Analytics module.");
            painter.Bullet("The Firebase plug of the Remote Config module.");
            painter.Bullet("The Crashlytics plug of the Crash Reporting module.");
            painter.Bullet("The game's own Firebase code - Messaging, anything else - through the same call.");
            painter.Paragraph(
                "Analytics and Remote Config stay free of Firebase: only their Firebase plugs reference this "
                + "module. A game on another provider does not need it.");
        }

        private void DrawSetup(HelpPainter painter)
        {
            painter.SubHeading("1. Firebase in the project");
            painter.Paragraph(
                "com.google.firebase.app and the SDKs the game uses, and Firebase's platform config files - "
                + "google-services.json and GoogleService-Info.plist - in Assets. Without the app package the "
                + "module compiles anyway: every caller hears false, with one warning that says so.");

            painter.Separator();
            painter.SubHeading("2. The Root");
            painter.Paragraph(
                "FirebaseInitServiceRoot into the scene the game boots from, from the module's Prefabs folder, "
                + "Initialize Order -89 - the head of the Publishing band, before Privacy, Consent, Analytics, Ads, "
                + "Attribution, Remote Config and Crash Reporting. The game's own Firebase code that injects "
                + "IFirebaseInitService while it binds is best a sub context on this Root's instance in the scene: it "
                + "binds right after the module, with no seat to pick. As a Root of its own it sits at -81.");
            painter.Image(_images.Get("FirebaseInitRootHierarchy.png"),
                "FirebaseInitServiceRoot at the top of MainScene's services, in its -89 seat.");
            painter.Note(
                "Important: the Firebase plugs of Analytics, Remote Config and Crash Reporting need this Root. Without it each "
                + "plug logs 'IFirebaseInitService is not bound' in Setup and is not plugged, so Analytics "
                + "sends nothing to Firebase and Remote Config answers no values.");
        }

        private void DrawUsage(HelpPainter painter)
        {
            painter.SubHeading("Wait before calling Firebase");
            painter.Code(
                "[Inject] private IFirebaseInitService _firebase { get; set; }\n"
                + "\n"
                + "public override void Execute()\n"
                + "{\n"
                + "    _firebase.WhenReady(available =>\n"
                + "    {\n"
                + "        if (available)\n"
                + "            FirebaseMessaging.TokenReceived += OnTokenReceived;\n"
                + "    });\n"
                + "}",
                "In a Command of the game's own; the module that calls Firebase references Modules.FirebaseInit.");
            painter.Note(
                "Important: never call FirebaseApp.CheckAndFixDependenciesAsync yourself. A second check makes "
                + "Firebase refuse the first, and the plugs wait it out - slower at every launch, with nothing "
                + "but log lines to say why.");
        }
    }
}

#endif
