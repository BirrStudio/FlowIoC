using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.RemoteConfigModule.Models;
using Modules.RemoteConfigModule.Services;

namespace Modules.RemoteConfigModule.Controllers
{
    /// <summary>Forgets the provider; the values already active stay.</summary>
    internal class UnplugProviderCommand : Command
    {
        [Inject] private IRemoteConfigModel _model { get; set; }

        [SignalParam] private IRemoteConfigProvider _provider { get; set; }

        public override void Execute()
        {
            if (_provider == null || _model.Provider != _provider)
            {
                FlowLogger.Log($"Unplug - '{_provider?.Name ?? "null"}' is not the plugged provider; nothing to unplug.");
                return;
            }

            _model.Unplug();
            FlowLogger.Log($"Unplug - {_provider.Name}");
        }
    }
}
