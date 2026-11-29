using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AttributionModule.Models;
using Modules.AttributionModule.Services;

namespace Modules.AttributionModule.Controllers
{
    /// <summary>Forgets the provider. The queue stays, for a provider plugged after it.</summary>
    internal class UnplugProviderCommand : Command
    {
        [Inject] private IAttributionModel _model { get; set; }

        [SignalParam] private IAttributionProvider _provider { get; set; }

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
