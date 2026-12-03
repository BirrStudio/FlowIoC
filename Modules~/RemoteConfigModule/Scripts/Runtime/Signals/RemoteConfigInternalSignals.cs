using System;
using FlowIoC.BaseModule.Signals;
using Modules.RemoteConfigModule.Services;

namespace Modules.RemoteConfigModule.Signals
{
    /// <summary>
    /// What the service says to the module's own commands. None of these leave the module, so they
    /// sit apart from the public holder in Scripts/Signals/ rather than widening what the module
    /// offers. There is no Incoming and no Outgoing here: an internal signal never crosses a boundary.
    /// </summary>
    internal class RemoteConfigInternalSignals : ISignalHolder
    {
        public Signal<IRemoteConfigProvider> Plug = new();
        public Signal<IRemoteConfigProvider> Unplug = new();
        public Signal Launched = new();
        public Signal<Action<bool>> FetchNow = new();
    }
}
