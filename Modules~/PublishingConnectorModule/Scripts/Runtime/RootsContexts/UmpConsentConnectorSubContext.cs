using FlowIoC.BaseModule.Connectors;
using FlowIoC.BaseModule.Contexts;
using Modules.AdsModule.Services;
using Modules.AnalyticsModule.Services;
using Modules.AttributionModule.Services;
using Modules.ConsentModule.Services;
using Modules.ConsentModule.Signals;
using Modules.PrivacyModule.Signals;
using Modules.PublishingConnectorModule.Controllers;

namespace Modules.PublishingConnectorModule.RootsContexts
{
    /// <summary>
    /// Where Consent meets the SDK modules and Privacy, for a game whose Consent Root plugs UMP
    /// (UmpConsentServiceContext). Ads waits for the answer - the game files a CD_Ads copy with
    /// InitializeOnLaunch off - and gets no consent flag: the answer is Recorded, and MAX and AdMob
    /// read the TCF string themselves. The answer goes to Analytics, to Attribution as Google's DMA
    /// signal, Attribution starts, then Ads starts. Privacy hears every answer too, and the form it
    /// asks for again after a deletion opens here.
    /// </summary>
    public class UmpConsentConnectorSubContext : Context
    {
        private const string GROUP = nameof(UmpConsentConnectorSubContext);

        private ConsentSignals _consentSignals;
        private PrivacySignals _privacySignals;

        public override void Setup()
        {
            base.Setup();

            _consentSignals = InjectionBinderCrossContext.GetInstance<ConsentSignals>();
            _privacySignals = InjectionBinderCrossContext.GetInstance<PrivacySignals>();

            IncomingSignals();
            OutgoingSignals();
        }

        private void IncomingSignals()
        {
            CommandBinder.Bind(_privacySignals.Outgoing.ConsentFormRequested).ToSequence<IConsentService.Commands.ShowPrivacyOptions>();
        }

        private void OutgoingSignals()
        {
            // Resolved goes out at launch and again after the privacy options; a second Initialize
            // is logged and ignored by Attribution and Ads.
            CommandBinder.Bind(_consentSignals.Outgoing.Resolved)
                .ToSequence<ToAnalyticsConsentCommand>()
                .ToSequence<IAnalyticsService.Commands.SetConsent>()
                .ToSequence<ToGoogleDmaCommand>()
                .ToSequence<IAttributionService.Commands.SetGoogleDma>()
                .ToSequence<IAttributionService.Commands.Initialize>()
                .ToSequence<IAdsService.Commands.Initialize>();

            _consentSignals.Outgoing.Resolved.Connect(_privacySignals.Incoming.ConsentResolved, GROUP);
        }

        public override void DestroyContext()
        {
            SignalConnector.DisconnectGroup(GROUP);
            base.DestroyContext();
        }
    }
}
