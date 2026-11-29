using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.AttributionModule.Data.ValueObjects;
using Modules.AttributionModule.Enums;
using Modules.AttributionModule.Models;
using Modules.AttributionModule.Signals;

namespace Modules.AttributionModule.Services
{
    /// <summary>
    /// The surface hands every call to a command through the internal signals, so each one is a
    /// step the Flow Console shows and the decisions - send, queue, hold - are taken in a Command.
    /// It holds nothing; the reads come from the model.
    /// </summary>
    public class AttributionService : IAttributionService
    {
        [Inject] private IAttributionModel _model { get; set; }
        [InjectSignal] private AttributionInternalSignals _signals { get; set; }

        public AttributionProviderState ProviderState => _model.ProviderState;

        public string ProviderName => _model.Provider?.Name ?? string.Empty;

        public bool IsForgotten => _model.IsForgotten;

        public void Initialize() => _signals.Initialize.Dispatch();

        public void TrackEvent(string name) => _signals.TrackEvent.Dispatch(name);

        public void TrackAdRevenue(AttributionAdRevenueVO revenue) => _signals.TrackAdRevenue.Dispatch(revenue);

        public void SetThirdPartySharing(bool enabled) => _signals.SetThirdPartySharing.Dispatch(enabled);

        public void SetGoogleDma(GoogleDmaVO dma) => _signals.SetGoogleDma.Dispatch(dma);

        public void ForgetDevice() => _signals.ForgetDevice.Dispatch();

        public void Plug(IAttributionProvider provider) => _signals.Plug.Dispatch(provider);

        public void Unplug(IAttributionProvider provider) => _signals.Unplug.Dispatch(provider);
    }
}
