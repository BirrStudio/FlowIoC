#if UNITY_EDITOR

using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.AttributionModule.AttributionTestModule.Signals;
using Modules.AttributionModule.Services;

namespace Modules.AttributionModule.AttributionTestModule.Controllers
{
    /// <summary>What the service knows, as the lines the label shows. Every send itself is a line in the Flow Console.</summary>
    public class ReportAttributionStateCommand : Command
    {
        [Inject] private IAttributionService _attribution { get; set; }
        [InjectSignal] private AttributionTestInternalSignals _signals { get; set; }

        public override void Execute()
        {
            string provider = _attribution.ProviderName.Length > 0 ? _attribution.ProviderName : "none";

            _signals.StateChanged.Dispatch(
                $"Provider: {provider}, {_attribution.ProviderState}\n"
                + $"Forgotten: {(_attribution.IsForgotten ? "yes - nothing more is sent" : "no")}\n"
                + "CD_Attribution_Test waits for Initialize: events queue until it is pressed.\n"
                + "Each send is a line in the Flow Console.");
        }
    }
}

#endif
