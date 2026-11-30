using FlowIoC.BaseModule.Signals;

namespace Modules.PrivacyModule.DeleteDataScreenModule.Signals
{
    public class DeleteDataScreenSignals : ISignalHolder
    {
        public DeleteDataScreenSignalsIncoming Incoming = new();
        public DeleteDataScreenSignalsOutgoing Outgoing = new();
    }

    public class DeleteDataScreenSignalsIncoming
    {
        /// <summary>Opens the confirmation over whatever is up - a settings popup, which stays open under it.</summary>
        public Signal OpenDeleteDataScreen = new();
    }

    public class DeleteDataScreenSignalsOutgoing
    {
        /// <summary>Delete was pressed; the screen has already closed itself. Cancel and the X announce nothing.</summary>
        public Signal Confirmed = new();

        /// <summary>The web request link was pressed; the screen stays up. Whoever knows the address opens it.</summary>
        public Signal WebRequestClicked = new();
    }
}
