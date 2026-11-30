using FlowIoC.BaseModule.Signals;

namespace Modules.PrivacyModule.PrivacyChoicesScreenModule.Signals
{
    public class PrivacyChoicesScreenSignals : ISignalHolder
    {
        public PrivacyChoicesScreenSignalsIncoming Incoming = new();
        public PrivacyChoicesScreenSignalsOutgoing Outgoing = new();
    }

    public class PrivacyChoicesScreenSignalsIncoming
    {
        /// <summary>Opens the screen over a settings popup, the toggle showing the saved do-not-sell choice.</summary>
        public Signal<bool> OpenPrivacyChoicesScreen = new();
    }

    public class PrivacyChoicesScreenSignalsOutgoing
    {
        /// <summary>The toggle was pressed: true opts out of selling and sharing. The screen stays up.</summary>
        public Signal<bool> DoNotSellToggled = new();
    }
}
