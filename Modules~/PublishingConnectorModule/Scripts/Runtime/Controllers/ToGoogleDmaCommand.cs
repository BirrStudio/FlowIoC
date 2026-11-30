using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.AttributionModule.Data.ValueObjects;
using Modules.ConsentModule.Shared.Data.ValueObjects;

namespace Modules.PublishingConnectorModule.Controllers
{
    /// <summary>
    /// The Consent module's answer as Google's DMA signal, for
    /// IAttributionService.Commands.SetGoogleDma behind it. eea is the GDPR geography - the answer
    /// says privacy options are required there; ad_personalization takes CanTrack, like the analytics
    /// hand-over, so an iOS player who refused tracking is not profiled.
    /// </summary>
    public class ToGoogleDmaCommand : Command
    {
        [SignalParam] private ConsentVO _consent { get; set; }

        public override void Execute()
        {
            Retain();
            Release(new GoogleDmaVO(_consent.PrivacyOptionsRequired, _consent.CanTrack, _consent.AdUserData));
        }
    }
}
