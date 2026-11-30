using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.SharedData;
using Modules.ConsentModule.Shared.Data.ValueObjects;
using Modules.PrivacyModule.Shared.Data.UnityObjects;

namespace Modules.PublishingConnectorModule.Controllers
{
    /// <summary>
    /// The Consent module's answer as Google consent mode's four flags, for
    /// IAnalyticsService.Commands.SetConsent behind it - with the do-not-sell choice Privacy
    /// publishes in RD_Privacy (AnalyticsConsentMapping).
    /// </summary>
    public class ToAnalyticsConsentCommand : Command
    {
        [Inject] private ISharedDataModel _sharedData { get; set; }

        [SignalParam] private ConsentVO _consent { get; set; }

        public override void Execute()
        {
            RD_Privacy privacy = _sharedData.GetScriptable<RD_Privacy>();

            Retain();
            Release(new AnalyticsConsentMapping().Map(_consent, privacy != null && privacy.DoNotSell));
        }
    }
}
