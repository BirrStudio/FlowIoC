using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AttributionModule.Models;
using Modules.AttributionModule.Services;

namespace Modules.AttributionModule.Controllers
{
    /// <summary>
    /// One provider, because one attribution SDK is what a game installs: two would count every
    /// install twice. A second plug is refused with an error naming both, and the first stays.
    /// </summary>
    internal class PlugProviderCommand : Command
    {
        [Inject] private IAttributionModel _model { get; set; }

        [SignalParam] private IAttributionProvider _provider { get; set; }

        public override void Execute()
        {
            if (_provider == null)
            {
                FlowLogger.LogError("Plug - a null provider was handed in; nothing plugged.");
                return;
            }

            if (_model.Provider != null)
            {
                FlowLogger.LogError(
                    $"Plug - '{_model.Provider.Name}' is already plugged; '{_provider.Name}' refused. One attribution SDK per game: list one plug on AttributionServiceRoot.");
                return;
            }

            _model.Plug(_provider);
            FlowLogger.Log($"Plug - {_provider.Name}");

            // The privacy choices held so far go to the SDK before anything else, a forgotten device
            // first: Adjust queues them and applies them at start.
            try
            {
                if (_model.IsForgotten)
                    _provider.ForgetDevice();

                if (_model.ThirdPartySharing.HasValue)
                    _provider.SetThirdPartySharing(_model.ThirdPartySharing.Value);

                if (_model.GoogleDma.HasValue)
                    _provider.SetGoogleDma(_model.GoogleDma.Value);
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"Plug - '{_provider.Name}' threw taking the privacy choices: {exception.Message}");
            }
        }
    }
}
