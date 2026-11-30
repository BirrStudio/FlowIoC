#if UNITY_EDITOR

using System.Collections.Generic;
using FlowIoC.Editor.Icons;

namespace FlowIoC.Editor.Help.Pages.Modules
{
    /// <summary>
    /// The Publishing Modules' Connector: its Root, the consent sub-context to list for the game's
    /// consent plug, and the crossings it owns so the game does not wire them twice.
    /// </summary>
    internal class PublishingConnectorModulePage : ModulePage
    {
        private readonly HelpImages _images = new HelpImages();

        public override string ModuleFolderName => "PublishingConnectorModule";

        public override string Category => "Publishing";

        public override string Title => "Publishing Connector Module";

        public override string Subtitle => "The wiring between Consent, Analytics, Attribution, Ads and Privacy";

        public override FlowIcon Icon => FlowIcon.Plug;

        public override IReadOnlyList<string> RequiredAssemblies => new[]
        {
            "Modules.Ads.Signals", "Modules.Consent.Signals", "Modules.Privacy.Signals", "Modules.Analytics",
            "Modules.Attribution"
        };

        public override IReadOnlyList<HelpTab> MoreTabs => new[]
        {
            new HelpTab("Setup", DrawSetup,
                "The Root beside the game's ConnectorRoot, and the one consent sub-context to list.",
                "Both consent sub-contexts listed run every step twice; the wrong one leaves Ads waiting "
                + "for a consent that never comes, or starting before it.")
        };

        public override string InstalledHint =>
            "Drop PublishingConnectorRoot into your boot scene at 97 and list the consent sub-context that "
            + "matches your Consent plug; the Setup tab has the steps.";

        public override string BodyHeadline => "The wiring every game wrote by hand.";

        public override string BodyTagline =>
            "One Connector of its own, installed once and the game's from then on.";

        public override void DrawBody(HelpPainter painter)
        {
            painter.SubHeading("What it wires");
            painter.Bullet(
                "MaxConsentConnectorSubContext or UmpConsentConnectorSubContext: Consent's answer to "
                + "Analytics' SetConsent, to Attribution's SetGoogleDma and Initialize - and, with UMP, to "
                + "Ads' Initialize; the answer to Privacy, and Privacy's request for the form back to "
                + "Consent's ShowPrivacyOptions.");
            painter.Bullet("AdsConnectorSubContext: Ads' RevenuePaid to Attribution's TrackAdRevenue, as applovin_max_sdk.");
            painter.Bullet(
                "PrivacyConnectorSubContext: Privacy's two screens to Privacy and back, and the do-not-sell "
                + "choice to Ads' SetDoNotSell, Attribution's SetThirdPartySharing and Analytics' SetConsent.");
            painter.Note(
                "Important: do not wire these crossings again in the game's own Connector, and keep no "
                + "sub-context there with one of these names. Wired twice, SetConsent and Attribution's "
                + "Initialize run twice. Two sub-contexts of the same name connect under one group name, so "
                + "when either one's DestroyContext disconnects its group, the other's edges go too. "
                + "Nothing reports either.");
            painter.Paragraph(
                "Its card says Update: never: the wiring is the game's once installed - another mediation's "
                + "revenue source, a step of its own.");
        }

        private void DrawSetup(HelpPainter painter)
        {
            painter.SubHeading("The Root");
            painter.Bullet(
                "PublishingConnectorRoot into the scene the game boots from, Initialize Order 97, ahead of "
                + "the game's ConnectorRoot at 98. A second Connector Root beside it is fine.");
            painter.Image(_images.Get("PublishingConnectorRootHierarchy.png"),
                "PublishingConnectorRoot in MainScene, at the head of the Core band.");

            painter.Separator();
            painter.SubHeading("The consent sub-context");
            painter.Bullet(
                "MaxConsentConnectorSubContext, listed as shipped, for MAX's own consent flow: Ads starts "
                + "MAX at launch (the shipped CD_Ads, InitializeOnLaunch on) and is handed nothing.");
            painter.Bullet(
                "UmpConsentConnectorSubContext for the UMP plug: Ads waits for the answer (a CD_Ads copy with "
                + "InitializeOnLaunch off) and is started here once it is in.");
            painter.Note(
                "Important: list exactly one. Both run every step twice; the wrong one either starts Ads "
                + "before the form is answered or leaves it waiting for good. Nothing reports either.");
        }
    }
}

#endif
