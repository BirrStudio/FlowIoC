using Modules.AnalyticsModule.Data.ValueObjects;
using Modules.ConsentModule.Shared.Data.ValueObjects;

namespace Modules.PublishingConnectorModule.Controllers
{
    /// <summary>
    /// The Consent module's answer as Google consent mode's four flags, the one translation both
    /// hand-overs to Analytics use. ad_personalization takes CanTrack rather than AdPersonalization,
    /// so an iOS player who refused the tracking prompt is not profiled, and is denied outright for a
    /// US player who opted out of selling and sharing.
    /// </summary>
    public class AnalyticsConsentMapping
    {
        public AnalyticsConsentVO Map(ConsentVO consent, bool doNotSell) =>
            new(consent.AnalyticsStorage, consent.AdStorage, consent.AdUserData, consent.CanTrack && !doNotSell);
    }
}
