using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Signals;

namespace Modules.RemoteConfigModule.Signals
{
    /// <summary>
    /// What the module announces. There is no Incoming: the way in is IRemoteConfigService, which
    /// other modules reference directly.
    /// </summary>
    public class RemoteConfigSignals : ISignalHolder
    {
        public RemoteConfigSignalsOutgoing Outgoing = new();
    }

    public class RemoteConfigSignalsOutgoing
    {
        /// <summary>The active values changed - persisted ones read at launch, or a fetch that brought new ones. Re-read here.</summary>
        public Signal Activated = new();

        /// <summary>A fetch ended; true when it succeeded.</summary>
        public Signal<bool> Fetched = new();

        /// <summary>The active values as "key = value" lines, for the Device Debugger.</summary>
        [DebugOption("Remote Config", "Active values")] public Signal<string> ActiveValuesText = new();

        /// <summary>The last fetch's outcome and time, for the Device Debugger.</summary>
        [DebugOption("Remote Config", "Last fetch")] public Signal<string> StatusText = new();
    }
}
