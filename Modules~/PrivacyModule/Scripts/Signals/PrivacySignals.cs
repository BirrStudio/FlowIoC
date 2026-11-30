using FlowIoC.BaseModule.Signals;
using Modules.ConsentModule.Shared.Data.ValueObjects;

namespace Modules.PrivacyModule.Signals
{
    /// <summary>
    /// The Privacy module's public surface: what a settings screen and the two privacy screens ask
    /// for, the consent answer it judges, and the choice it hands to the ad and attribution SDKs.
    /// </summary>
    public class PrivacySignals : ISignalHolder
    {
        public PrivacySignalsIncoming Incoming = new();
        public PrivacySignalsOutgoing Outgoing = new();
    }

    public class PrivacySignalsIncoming
    {
        /// <summary>Delete my data was confirmed: everything on the device goes and the game starts again as freshly installed.</summary>
        public Signal DeleteData = new();

        /// <summary>The web request link was pressed: the delete-data page in CD_Privacy opens.</summary>
        public Signal OpenDeleteDataUrl = new();

        /// <summary>Your Privacy Choices was pressed: the screen is asked for with the saved choice.</summary>
        public Signal OpenPrivacyChoices = new();

        /// <summary>The US player's do-not-sell choice changed: true opts out of selling and sharing.</summary>
        public Signal<bool> SetDoNotSell = new();

        /// <summary>The consent answer, at launch and after the privacy options: whether the US button shows, and whether the form must open again.</summary>
        public Signal<ConsentVO> ConsentResolved = new();
    }

    public class PrivacySignalsOutgoing
    {
        /// <summary>The do-not-sell choice to hand to the SDKs: at launch, before any SDK starts, and on every change.</summary>
        public Signal<bool> DoNotSellChanged = new();

        /// <summary>Your Privacy Choices should open, showing this do-not-sell value.</summary>
        public Signal<bool> PrivacyChoicesScreenRequested = new();

        /// <summary>The consent form must open again: the answer has no consent where one is required.</summary>
        public Signal ConsentFormRequested = new();

        /// <summary>
        /// A deletion is under way: the pending flag is on disk and nothing is deleted yet. A game
        /// that keeps the player's data somewhere Privacy does not know - scheduled notifications,
        /// a backend - wires this to the step that clears it, in its own Connector.
        /// </summary>
        public Signal DataDeleting = new();
    }
}
