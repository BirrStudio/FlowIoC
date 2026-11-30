#if UNITY_EDITOR
using FlowIoC.BaseModule.Signals;

namespace Modules.PrivacyModule.PrivacyTestModule.PrivacyControlsScreenModule.Signals
{
    /// <summary>The Privacy test scene's two buttons, standing in for a game's settings screen.</summary>
    public class PrivacyControlsScreenSignals : ISignalHolder
    {
        public PrivacyControlsScreenSignalsIncoming Incoming = new();
        public PrivacyControlsScreenSignalsOutgoing Outgoing = new();
    }

    public class PrivacyControlsScreenSignalsIncoming
    {
    }

    public class PrivacyControlsScreenSignalsOutgoing
    {
        /// <summary>Delete my data was pressed.</summary>
        public Signal DeleteMyDataClicked = new();

        /// <summary>Your Privacy Choices was pressed.</summary>
        public Signal PrivacyChoicesClicked = new();
    }
}
#endif
