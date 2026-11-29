using FlowIoC.BaseModule.Signals;
using Modules.AttributionModule.Data.ValueObjects;
using Modules.AttributionModule.Services;

namespace Modules.AttributionModule.Signals
{
    /// <summary>
    /// What the service says to its own commands. Dispatched by nothing outside this assembly.
    /// There is no Incoming and no Outgoing here: those two halves say what a module accepts and
    /// announces across a boundary, and an internal signal never crosses one.
    /// </summary>
    internal class AttributionInternalSignals : ISignalHolder
    {
        public Signal<IAttributionProvider> Plug = new();
        public Signal<IAttributionProvider> Unplug = new();
        public Signal Launched = new();
        public Signal Initialize = new();
        public Signal<bool> ProviderReady = new();
        public Signal<string> TrackEvent = new();
        public Signal<AttributionAdRevenueVO> TrackAdRevenue = new();
        public Signal<bool> SetThirdPartySharing = new();
        public Signal<GoogleDmaVO> SetGoogleDma = new();
        public Signal ForgetDevice = new();
    }
}
