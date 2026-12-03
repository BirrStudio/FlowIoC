#if UNITY_EDITOR

using System.Collections.Generic;
using FlowIoC.Editor.Icons;

namespace FlowIoC.Editor.Help.Pages.Modules
{
    /// <summary>
    /// The crash reporting module: what it reports by itself, the socket and the Crashlytics plug,
    /// and the two setup steps that fail silently when skipped.
    /// </summary>
    internal class CrashReportingModulePage : ModulePage
    {
        private readonly HelpImages _images = new HelpImages();

        public override string ModuleFolderName => "CrashReportingModule";

        public override string Category => "Publishing";

        public override string Title => "Crash Reporting Module";

        public override string Subtitle => "Crashes and logged errors reported by themselves - Crashlytics, or your own SDK";

        public override FlowIcon Icon => FlowIcon.Bolt;

        public override IReadOnlyList<HelpTab> MoreTabs => new[]
        {
            new HelpTab("Setup", DrawSetup,
                "The Root in the boot scene, the Crashlytics SDK, the plug on the Root's Sub Context Types.",
                "With no plug listed the Editor logs what would be sent and a device build reports nothing, "
                + "with one warning; with the SDK missing the plug is not compiled."),
            new HelpTab("Usage", DrawUsage,
                "Nothing for a crash or a logged error; LogException for one the game keeps quiet about.",
                "The game logs its faults once with FlowLogger.LogError, as it already does, and each becomes "
                + "a report.")
        };

        public override string InstalledHint =>
            "Drop CrashReportingServiceRoot into your boot scene and add FirebaseCrashReportingServiceContext "
            + "to its Sub Context Types; the Setup tab has the steps.";

        public override string BodyHeadline =>
            "Every crash and every error the game logs reaches the crash console by itself.";

        public override string BodyTagline =>
            "Uncaught exceptions and native crashes are reported as fatal by the SDK; every FlowLogger.LogError "
            + "line goes out as a non-fatal, once per fault and session, with no call at the catch.";

        public override void DrawBody(HelpPainter painter)
        {
            painter.Image(_images.Get("CrashReportingTestScene.png"),
                "CrashReportingTestScene in play: an error logged twice, a caught exception and a breadcrumb "
                + "queued, then sent once the recording plug answered ready.");

            painter.Separator();
            painter.SubHeading("What it gives you");
            painter.Bullet(
                "Every Error and Assert line in Unity's log as a non-fatal - every FlowLogger.LogError - with "
                + "the stack trace Unity recorded and the console's colour tags taken off.");
            painter.Bullet(
                "ICrashReportingService: LogException for a fault the game catches and keeps quiet about, Log "
                + "for a breadcrumb shown beside the next report.");
            painter.Bullet(
                "One report per fault and session, 30 faults at most, and the reports kept while the SDK comes "
                + "up - all three set in CD_CrashReporting.");
            painter.Bullet(
                "A socket: ICrashReportingProvider. The shipped Crashlytics plug compiles only when its SDK is "
                + "in the project; a game's own plug is one class and one hosted context.");
            painter.Bullet(
                "Two Device Debugger buttons under Crash Reporting - an uncaught exception and a native crash - "
                + "in the Editor and a Development Build only.");

            painter.Separator();
            painter.SubHeading("When it reports");
            painter.Paragraph(
                "The log hook is attached while the module binds, at -82: every Root after it, and every Setup "
                + "and Launch in the scene, is covered. Reports wait until the plug answers, then go out in "
                + "order; a plug that fails drops them. A failure inside the module is a warning, never an "
                + "error - an error line would come straight back as a report.");
        }

        private void DrawSetup(HelpPainter painter)
        {
            painter.SubHeading("1. The Root");
            painter.Paragraph(
                "CrashReportingServiceRoot into the scene the game boots from, from the module's Prefabs folder, "
                + "Initialize Order -82 - the end of the Publishing band, after Firebase Init. CD_CrashReporting "
                + "ships filed on its adapter: ReportLoggedErrors (on), SessionCap (30), PendingCap (50).");
            painter.Image(_images.Get("CrashReportingRootHierarchy.png"),
                "CrashReportingServiceRoot in MainScene, at the end of the Publishing band.");
            painter.Image(_images.Get("CrashReportingRootAdapter.png"),
                "The Root's adapter, with CD_CrashReporting in its slot.");

            painter.Separator();
            painter.SubHeading("2. Crashlytics");
            painter.Paragraph(
                "com.google.firebase.crashlytics in the project, with Firebase's own setup done. From the UPM "
                + "package the plug compiles by itself; from the .unitypackage, add FLOWIOC_FIREBASE_CRASHLYTICS "
                + "to Scripting Define Symbols. FirebaseInitServiceRoot from the Firebase Init module goes into "
                + "the same scene.");

            painter.Separator();
            painter.SubHeading("3. The plug");
            painter.Paragraph(
                "On CrashReportingServiceRoot, Sub Context Types > Add > FirebaseCrashReportingServiceContext, "
                + "AutoSetup on.");
            painter.Note(
                "Important: with no plug listed nothing reaches Crashlytics. The Editor logs what would be sent, "
                + "which looks like it works; a device build warns once and reports nothing.");
            painter.Note(
                "Important: the plug needs FirebaseInitServiceRoot. Without it the plug logs "
                + "'IFirebaseInitService is not bound' in Setup and is not plugged.");

            painter.Separator();
            painter.SubHeading("4. Symbols for native crashes");
            painter.Paragraph(
                "A native crash reads only with the IL2CPP symbols uploaded: firebase crashlytics:symbols:upload "
                + "--app=<Firebase app id> <symbols folder>.");
        }

        private void DrawUsage(HelpPainter painter)
        {
            painter.SubHeading("A fault the game logs");
            painter.Paragraph(
                "Nothing to add. A caught fault logged with FlowLogger.LogError is reported as a non-fatal by "
                + "itself, and the same fault logged every frame is one report.");

            painter.Separator();
            painter.SubHeading("A fault the game keeps quiet about");
            painter.Code(
                "[Inject] private ICrashReportingService _crashReporting { get; set; }\n"
                + "\n"
                + "try { _save.Write(); }\n"
                + "catch (IOException exception)\n"
                + "{\n"
                + "    _crashReporting.LogException(exception);\n"
                + "}",
                "In a Command of the game's own; the module references Modules.CrashReporting.");

            painter.Separator();
            painter.SubHeading("A breadcrumb");
            painter.Code(
                "_crashReporting.Log(\"Opened the shop\");",
                "Shown beside the next report from the session, never reported alone.");
        }
    }
}

#endif
