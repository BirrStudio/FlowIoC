using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AttributionModule.Models;

namespace Modules.AttributionModule.Controllers
{
    /// <summary>
    /// Kept as the current value and handed at once to a plugged provider, whatever its state - before
    /// it starts too, which Adjust applies at start; a provider plugged later gets it as it plugs.
    /// </summary>
    internal class SetThirdPartySharingCommand : Command
    {
        [Inject] private IAttributionModel _model { get; set; }

        [SignalParam] private bool _enabled { get; set; }

        public override void Execute()
        {
            _model.SetThirdPartySharing(_enabled);
            FlowLogger.Log($"ThirdPartySharing - {(_enabled ? "on" : "off")}");

            if (_model.Provider == null)
                return;

            try
            {
                _model.Provider.SetThirdPartySharing(_enabled);
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"ThirdPartySharing - '{_model.Provider.Name}' threw: {exception.Message}");
            }
        }
    }
}
