#if UNITY_EDITOR

using System.Collections.Generic;
using FlowIoC.Editor.Icons;

namespace FlowIoC.Editor.Help.Pages.Modules
{
    /// <summary>
    /// The privacy module: Delete my data and its recovery after a kill, the US do-not-sell choice,
    /// the consent form asked again, its two screens, and what the game wires itself.
    /// </summary>
    internal class PrivacyModulePage : ModulePage
    {
        private readonly HelpImages _images = new HelpImages();

        public override string ModuleFolderName => "PrivacyModule";

        public override string Category => "Publishing";

        public override string Title => "Privacy Module";

        public override string Subtitle => "Delete my data and Your Privacy Choices, the way the stores require them";

        public override FlowIcon Icon => FlowIcon.Shield;

        public override IReadOnlyList<string> RequiredAssemblies => new[]
        {
            "Modules.Consent", "Modules.Analytics", "Modules.Attribution", "Modules.LocalSave"
        };

        public override IReadOnlyList<HelpTab> MoreTabs => new[]
        {
            new HelpTab("Setup", DrawSetup,
                "The Root ahead of the SDK modules, its three assets, and the Publishing Connector.",
                "A Root after Consent or Ads hands the do-not-sell choice out after the SDKs started; an "
                + "SD_Privacy not filed on LocalSaveServiceRoot is never saved."),
            new HelpTab("Usage", DrawUsage,
                "The settings screen's two buttons, and data Privacy does not know about.",
                "What opens the two screens is the game's own Connector; DataDeleting is the hook for "
                + "anything else the deletion must clear.")
        };

        public override string InstalledHint =>
            "Drop PrivacySystemRoot into your boot scene at -88, ahead of the SDK modules, and install the "
            + "Publishing Connector; the Setup tab has the steps.";

        public override string BodyHeadline => "Delete my data, and the choice not to be sold.";

        public override string BodyTagline =>
            "Everything the player left on the device goes and the game starts again as installed; a US "
            + "player's do-not-sell choice reaches every SDK before it starts.";

        public override void DrawBody(HelpPainter painter)
        {
            painter.SubHeading("What it gives you");
            painter.Bullet(
                "Incoming.DeleteData: a flag written to PlayerPrefs first, Outgoing.DataDeleting, then "
                + "Analytics' ResetData, Attribution's ForgetDevice, Consent's Reset, LocalSave's ResetAll, "
                + "every PlayerPrefs key, the flag cleared, and the scene reloaded.");
            painter.Bullet(
                "A deletion a kill cut short is finished at the next launch: every step after the flag, "
                + "DataDeleting included, in the same order.");
            painter.Bullet(
                "Incoming.SetDoNotSell, kept in SD_Privacy and announced on Outgoing.DoNotSellChanged - at "
                + "launch too, before the SDK modules start.");
            painter.Bullet(
                "Incoming.ConsentResolved: RD_Privacy.ShowUsChoices for a US or unknown country, and the "
                + "consent form asked for again on Outgoing.ConsentFormRequested when a deletion left "
                + "consent unknown where it is required - once a session.");
            painter.Bullet(
                "Two screens, DeleteDataScreen and PrivacyChoicesScreen, in a plain look for the game to "
                + "restyle. Installing the module registers both in Addressables.");
            painter.Image(_images.Get("PrivacyDeleteDataScreen.png"),
                "DeleteDataScreen over PrivacyTestScene: Delete, Cancel, and the link to deletion on the web.");
            painter.Image(_images.Get("PrivacyChoicesScreen.png"),
                "PrivacyChoicesScreen with the do-not-sell choice switched on.");
            painter.Note(
                "Important: the two screens are the game's once installed. Their cards say Update: never, "
                + "so an update of Privacy never touches them; a fix to a shipped screen is described in "
                + "the CHANGELOG to apply by hand.");

            painter.Separator();
            painter.SubHeading("Trying it out");
            painter.Paragraph(
                "Open PrivacyTestScene and press Play. Its two buttons stand in for a settings screen: "
                + "Delete my data runs the whole deletion and loads the scene at build index 0, and Your "
                + "Privacy Choices toggles the choice that the Flow Console shows reaching Ads, Attribution "
                + "and Analytics. The scene files SD_Privacy_Test with IsTest on, so nothing is saved.");
            painter.Note(
                "In the Editor the deletion clears this project's PlayerPrefs on this machine, as a fresh "
                + "install has none.");
        }

        private void DrawSetup(HelpPainter painter)
        {
            painter.SubHeading("The Root");
            painter.Bullet(
                "PrivacySystemRoot into the scene the game boots from, Initialize Order -88 - ahead of "
                + "Consent (-87), Analytics (-86), Ads (-85) and Attribution (-84). CD_Privacy and "
                + "RD_Privacy ship in its Shared Scriptables, SD_Privacy in its own.");
            painter.Image(_images.Get("PrivacyRootHierarchy.png"),
                "PrivacySystemRoot in MainScene, ahead of the SDK modules' Roots.");
            painter.Image(_images.Get("PrivacyRootAdapter.png"),
                "Its adapter as it ships: SD_Privacy in the Scriptable Map, CD_Privacy and RD_Privacy in the Shared one.");
            painter.Note(
                "Important: file SD_Privacy on LocalSaveServiceRoot as well, under the name SD_Privacy. "
                + "Without it the do-not-sell choice is set and never saved, and comes back off at the next "
                + "launch; nothing reports it.");

            painter.Separator();
            painter.SubHeading("CD_Privacy");
            painter.Bullet("DeleteDataUrl - the page where a player asks for deletion on the web. Empty opens nothing and warns.");
            painter.Bullet("UsCountryCodes - the countries that get Your Privacy Choices; US as shipped.");
            painter.Bullet("ReloadSceneName - the scene a deletion loads. Empty loads build index 0.");
            painter.Note(
                "Important: the reload is single mode, so every scene goes - except a persistent Root, "
                + "which survives it and keeps what it held. A game that loads levels additively leaves "
                + "ReloadSceneName on its boot scene, never a level.");

            painter.Separator();
            painter.SubHeading("The wiring");
            painter.Paragraph(
                "Install the Publishing Connector: it carries the consent answer in, the choice out to the "
                + "SDKs, and Privacy to its screens.");
            painter.PageLink("Publishing Connector Module");
        }

        private void DrawUsage(HelpPainter painter)
        {
            painter.SubHeading("The settings screen's buttons");
            painter.Paragraph("In the game's own Connector, where its settings screen's signals are:");
            painter.Code(
                "_settingsScreenSignals.Outgoing.DeleteMyDataClicked\n"
                + "    .Connect(_deleteDataScreenSignals.Incoming.OpenDeleteDataScreen, GROUP);\n"
                + "_settingsScreenSignals.Outgoing.PrivacyChoicesClicked\n"
                + "    .Connect(_privacySignals.Incoming.OpenPrivacyChoices, GROUP);");
            painter.Paragraph(
                "The settings screen shows Your Privacy Choices while RD_Privacy.ShowUsChoices is set, read "
                + "through ISharedDataModel by the Command that opens it.");

            painter.Separator();
            painter.SubHeading("Data Privacy does not know about");
            painter.Paragraph(
                "Outgoing.DataDeleting goes out once the flag is on disk and before anything is deleted - "
                + "on a deletion a launch finishes after a kill too. Bind what else must go to it, in the "
                + "game's own Connector:");
            painter.Code(
                "CommandBinder.Bind(_privacySignals.Outgoing.DataDeleting)\n"
                + "    .ToSequence<IMobileNotificationService.Commands.CancelAll>();");
            painter.Note(
                "Important: a game with scheduled notifications that skips this keeps them after Delete "
                + "my data - a reminder for a player the game has just forgotten. Nothing reports it.");
        }
    }
}

#endif
