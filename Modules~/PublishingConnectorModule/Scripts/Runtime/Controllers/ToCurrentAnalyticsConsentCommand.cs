using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.SharedData;
using Modules.ConsentModule.Shared.Data.UnityObjects;

namespace Modules.PublishingConnectorModule.Controllers
{
    /// <summary>
    /// The do-not-sell choice changed: the consent already resolved goes to
    /// IAnalyticsService.Commands.SetConsent behind it again, with the new choice. Before consent
    /// is resolved - the choice handed out at launch - there is nothing to re-apply, and the
    /// sequence stops here; the first answer carries the choice itself.
    /// </summary>
    public class ToCurrentAnalyticsConsentCommand : Command
    {
        [Inject] private ISharedDataModel _sharedData { get; set; }

        [SignalParam] private bool _doNotSell { get; set; }

        public override void Execute()
        {
            RD_Consent consent = _sharedData.GetScriptable<RD_Consent>();

            Retain();

            if (consent == null || !consent.IsResolved)
            {
                Stop();
                return;
            }

            Release(new AnalyticsConsentMapping().Map(consent.Current, _doNotSell));
        }
    }
}
