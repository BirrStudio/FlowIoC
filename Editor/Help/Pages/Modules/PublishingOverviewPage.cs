#if UNITY_EDITOR

using System.Collections.Generic;
using FlowIoC.Editor.Icons;

namespace FlowIoC.Editor.Help.Pages.Modules
{
    /// <summary>
    /// The Publishing Modules as a group: what a publisher asks every game for before launch, which
    /// module does which part, what the Publishing Connector wires, what the game still wires
    /// itself, and the Install All button.
    /// </summary>
    internal class PublishingOverviewPage : ModuleCategoryOverview
    {
        public override string Category => "Publishing";

        public override IReadOnlyList<string> ModuleFolderNames => new[]
        {
            "ConsentModule", "FirebaseInitModule", "AnalyticsModule", "AttributionModule", "AdsModule", "RemoteConfigModule",
            "CrashReportingModule",
            "LocalSaveModule", "PrivacyModule", "PublishingConnectorModule"
        };

        public override string Title => "Publishing Overview";

        public override string Subtitle => "The SDK stack a publisher asks for, wired and installed together";

        public override FlowIcon Icon => FlowIcon.Grid;

        protected override string BodyHeadline => "What a publisher asks for, in one install.";

        protected override string BodyTagline =>
            "Ads, analytics, consent, attribution, Delete my data and the US do-not-sell choice - and the "
            + "wiring between them, which every game used to write by hand.";

        protected override void DrawBody(HelpPainter painter)
        {
            painter.SubHeading("What the group is");
            painter.Bullet("Consent asks for consent and, on iOS, for tracking, and announces the answer.");
            painter.Bullet("Analytics and Attribution log events and installs, and wait for that answer.");
            painter.Bullet("Ads shows rewarded and interstitial ads and a banner, and reports what each impression paid.");
            painter.Bullet("Remote Config fetches the values the publisher sets in a console, read with the game's own default.");
            painter.Bullet(
                "Firebase Init checks Firebase once for the app; the Firebase plugs of Analytics and Remote "
                + "Config, and the game's own Firebase code, wait on it.");
            painter.Bullet("Crash Reporting sends crashes and every error the game logs to Crashlytics.");
            painter.Bullet(
                "Privacy runs Delete my data - finished at the next launch if the app was killed half way - "
                + "and keeps the US do-not-sell choice, handed to the SDKs before any of them starts. Its "
                + "two screens, the confirmation and Your Privacy Choices, are the game's once installed.");
            painter.Bullet(
                "The Publishing Connector wires them to each other. LocalSave, which Privacy resets, is "
                + "installed with them when the project does not have it.");
            painter.Paragraph(
                "Install All copies in every module of the group the project does not have, and touches "
                + "none it has. Each module's page keeps its own button and its setup steps.");

            painter.Separator();
            painter.SubHeading("What the Publishing Connector wires");
            painter.Bullet(
                "Consent's answer to Analytics, to Attribution as Google's DMA signal, then Attribution "
                + "starts; to Privacy, which decides whether the US button shows and whether the form must "
                + "be asked again after a deletion.");
            painter.Bullet("What an ad impression paid, to Attribution as ad revenue.");
            painter.Bullet(
                "Privacy's do-not-sell choice to Ads, to Attribution as third-party sharing, and to "
                + "Analytics as ad personalization denied.");
            painter.Bullet("Privacy to its two screens and back.");
            painter.Note(
                "Important: do not wire the same crossings again in the game's own Connector, and keep no "
                + "sub-context there named ConsentConnectorSubContext, MaxConsentConnectorSubContext, "
                + "UmpConsentConnectorSubContext, AdsConnectorSubContext or PrivacyConnectorSubContext. "
                + "Wired twice, SetConsent and Attribution's Initialize run twice. Two sub-contexts of the "
                + "same name connect under one group name, so when either one's DestroyContext "
                + "disconnects its group, the other's edges go too. Nothing reports either.");

            painter.Separator();
            painter.SubHeading("What the game still wires");
            painter.Bullet(
                "Its settings screen: Delete my data to DeleteDataScreenSignals.Incoming.OpenDeleteDataScreen, "
                + "Your Privacy Choices to PrivacySignals.Incoming.OpenPrivacyChoices, shown while "
                + "RD_Privacy.ShowUsChoices is set, and a privacy options button to "
                + "IConsentService.Commands.ShowPrivacyOptions.");
            painter.Bullet(
                "Privacy's Outgoing.DataDeleting, for data the game keeps where Privacy does not reach - "
                + "IMobileNotificationService.Commands.CancelAll for a game with notifications.");
            painter.Bullet("Its own analytics events, and what its screens hear from Ads.");
        }
    }
}

#endif
