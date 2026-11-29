using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AttributionModule.Data.ValueObjects;
using Modules.AttributionModule.Models;

namespace Modules.AttributionModule.Controllers
{
    /// <summary>
    /// Kept as the current value and handed at once to a plugged provider, whatever its state - before
    /// it starts too, which Adjust applies at start; a provider plugged later gets it as it plugs.
    /// </summary>
    internal class SetGoogleDmaCommand : Command
    {
        [Inject] private IAttributionModel _model { get; set; }

        [SignalParam] private GoogleDmaVO _dma { get; set; }

        public override void Execute()
        {
            _model.SetGoogleDma(_dma);
            FlowLogger.Log($"GoogleDma - {_dma}");

            if (_model.Provider == null)
                return;

            try
            {
                _model.Provider.SetGoogleDma(_dma);
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"GoogleDma - '{_model.Provider.Name}' threw: {exception.Message}");
            }
        }
    }
}
