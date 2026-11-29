using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AdsModule.Models;
using Modules.AdsModule.Services;

namespace Modules.AdsModule.Controllers
{
    /// <summary>
    /// Kept as the current value and applied at once to a plugged provider, whatever its state; a
    /// provider plugged later gets it before it initializes, the way it gets consent.
    /// </summary>
    internal class SetDoNotSellCommand : Command
    {
        [Inject] private IAdsModel _model { get; set; }

        [SignalParam] private bool _doNotSell { get; set; }

        public override void Execute()
        {
            _model.SetDoNotSell(_doNotSell);
            FlowLogger.Log($"DoNotSell - {_doNotSell}");

            IAdsProvider provider = _model.Provider;

            if (provider == null)
                return;

            try
            {
                provider.SetDoNotSell(_doNotSell);
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"DoNotSell - '{provider.Name}' threw: {exception.Message}");
            }
        }
    }
}
