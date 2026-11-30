using FlowIoC.BaseModule.Connectors;
using FlowIoC.BaseModule.Contexts;
using Modules.AdsModule.Services;
using Modules.AnalyticsModule.Services;
using Modules.AttributionModule.Services;
using Modules.PrivacyModule.DeleteDataScreenModule.Signals;
using Modules.PrivacyModule.PrivacyChoicesScreenModule.Signals;
using Modules.PrivacyModule.Signals;
using Modules.PublishingConnectorModule.Controllers;

namespace Modules.PublishingConnectorModule.RootsContexts
{
    /// <summary>
    /// Where Privacy meets its two screens and the SDK modules. The confirmation's Delete is
    /// Privacy's to carry out and its web link Privacy's to open; Your Privacy Choices opens with
    /// the choice Privacy sends, every press on its toggle goes back to Privacy to be kept, and the
    /// choice Privacy announces goes on to Ads, Attribution and Analytics. What opens the two
    /// screens - a settings screen's buttons - is the game's own Connector. Nothing here decides.
    /// </summary>
    public class PrivacyConnectorSubContext : Context
    {
        private const string GROUP = nameof(PrivacyConnectorSubContext);

        private PrivacySignals _privacySignals;
        private DeleteDataScreenSignals _deleteDataScreenSignals;
        private PrivacyChoicesScreenSignals _privacyChoicesScreenSignals;

        public override void Setup()
        {
            base.Setup();

            _privacySignals = InjectionBinderCrossContext.GetInstance<PrivacySignals>();
            _deleteDataScreenSignals = InjectionBinderCrossContext.GetInstance<DeleteDataScreenSignals>();
            _privacyChoicesScreenSignals = InjectionBinderCrossContext.GetInstance<PrivacyChoicesScreenSignals>();

            IncomingSignals();
            OutgoingSignals();
        }

        private void IncomingSignals()
        {
            _deleteDataScreenSignals.Outgoing.Confirmed.Connect(_privacySignals.Incoming.DeleteData, GROUP);
            _deleteDataScreenSignals.Outgoing.WebRequestClicked.Connect(_privacySignals.Incoming.OpenDeleteDataUrl, GROUP);
            _privacyChoicesScreenSignals.Outgoing.DoNotSellToggled.Connect(_privacySignals.Incoming.SetDoNotSell, GROUP);
        }

        private void OutgoingSignals()
        {
            _privacySignals.Outgoing.PrivacyChoicesScreenRequested.Connect(_privacyChoicesScreenSignals.Incoming.OpenPrivacyChoicesScreen, GROUP);

            // The do-not-sell choice, at launch before any SDK starts and on every change: Ads gets
            // it as do-not-sell, Attribution as third-party sharing turned off, and Analytics as
            // ad_personalization denied - re-applied to the consent already resolved.
            CommandBinder.Bind(_privacySignals.Outgoing.DoNotSellChanged)
                .ToSequence<ToDoNotSellCommand>()
                .ToSequence<IAdsService.Commands.SetDoNotSell>()
                .ToSequence<ToThirdPartySharingCommand>()
                .ToSequence<IAttributionService.Commands.SetThirdPartySharing>()
                .ToSequence<ToCurrentAnalyticsConsentCommand>()
                .ToSequence<IAnalyticsService.Commands.SetConsent>();
        }

        public override void DestroyContext()
        {
            SignalConnector.DisconnectGroup(GROUP);
            base.DestroyContext();
        }
    }
}
