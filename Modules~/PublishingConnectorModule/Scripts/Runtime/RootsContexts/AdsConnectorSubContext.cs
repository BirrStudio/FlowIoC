using FlowIoC.BaseModule.Contexts;
using Modules.AdsModule.Signals;
using Modules.AttributionModule.Services;
using Modules.PublishingConnectorModule.Controllers;

namespace Modules.PublishingConnectorModule.RootsContexts
{
    /// <summary>
    /// Where Ads meets Attribution: what an impression paid goes on as ad revenue; Attribution drops
    /// it when CD_Attribution.TrackAdRevenue is off. What a game's own screens hear from Ads - an
    /// offer's video button following ReadyChanged - stays in the game's Connector.
    /// </summary>
    public class AdsConnectorSubContext : Context
    {
        private AdsSignals _adsSignals;

        public override void Setup()
        {
            base.Setup();

            _adsSignals = InjectionBinderCrossContext.GetInstance<AdsSignals>();

            OutgoingSignals();
        }

        private void OutgoingSignals()
        {
            CommandBinder.Bind(_adsSignals.Outgoing.RevenuePaid)
                .ToSequence<ToAttributionRevenueCommand>()
                .ToSequence<IAttributionService.Commands.TrackAdRevenue>();
        }
    }
}
