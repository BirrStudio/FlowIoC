using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AttributionModule.Enums;
using Modules.AttributionModule.Models;
using Modules.AttributionModule.Services;
using Modules.AttributionModule.Signals;

namespace Modules.AttributionModule.Controllers
{
    /// <summary>
    /// Starts the plugged provider, once initialize has been requested and it is still Plugged.
    /// The privacy choices have reached it already - as it plugged, or as they were set - which is
    /// what Adjust wants: third-party sharing and the forget before InitSdk. The answer
    /// comes back on ProviderReady; an Initialize that throws is the SDK refusing, and the provider
    /// is Failed on the spot, its queue dropped.
    /// </summary>
    internal class InitializeProviderCommand : Command
    {
        [Inject] private IAttributionModel _model { get; set; }
        [InjectSignal] private AttributionInternalSignals _signals { get; set; }

        public override void Execute()
        {
            IAttributionProvider provider = _model.Provider;

            if (!_model.IsInitializeRequested || provider == null || _model.ProviderState != AttributionProviderState.Plugged)
                return;

            _model.SetProviderState(AttributionProviderState.Initializing);
            FlowLogger.Log($"Initialize - {provider.Name}");

            // The provider answers after this step has ended, on a pooled instance that no longer
            // holds its injections, so the holder the answer dispatches on is read here.
            AttributionInternalSignals signals = _signals;

            try
            {
                provider.Initialize(ready => signals.ProviderReady.Dispatch(ready));
            }
            catch (Exception exception)
            {
                _model.SetProviderState(AttributionProviderState.Failed);
                int dropped = _model.ClearPending();
                FlowLogger.LogError($"Initialize - '{provider.Name}' threw: {exception.Message}; {dropped} queued send(s) dropped.");
            }
        }
    }
}
