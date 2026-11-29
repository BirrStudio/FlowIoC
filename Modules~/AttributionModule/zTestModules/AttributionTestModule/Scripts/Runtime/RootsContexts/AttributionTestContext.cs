#if UNITY_EDITOR

using FlowIoC.BaseModule.Contexts;
using Modules.AttributionModule.AttributionTestModule.Controllers;
using Modules.AttributionModule.AttributionTestModule.Signals;
using Modules.AttributionModule.AttributionTestModule.ViewsMediators;
using Modules.AttributionModule.Data.ValueObjects;
using Modules.AttributionModule.Services;

namespace Modules.AttributionModule.AttributionTestModule.RootsContexts
{
    /// <summary>
    /// Every button is one of the shipped steps, bound the way a game binds it, and each flow ends
    /// by re-reading the state. The scene's CD_Attribution_Test waits for Initialize, so the events
    /// pressed first show the queue and the privacy choices reach the mock before it starts.
    /// </summary>
    public class AttributionTestContext : Context
    {
        private AttributionTestInternalSignals _signals;

        public override void SignalBindings()
        {
            base.SignalBindings();

            _signals = InjectionBinder.Bind<AttributionTestInternalSignals>();
        }

        public override void MediationBindings()
        {
            base.MediationBindings();

            MediationBinder.Bind<AttributionTestView>().To<AttributionTestMediator>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();

            CommandBinder.Bind(_signals.TrackEvent)
                .ToSequence<IAttributionService.Commands.TrackEvent>("0010_reach_level")
                .ToSequence<ReportAttributionStateCommand>();

            CommandBinder.Bind(_signals.TrackAdRevenue)
                .ToSequence<IAttributionService.Commands.TrackAdRevenue>(
                    new AttributionAdRevenueVO("applovin_max_sdk", 0.0123, "USD", "AppLovin", "test_unit", "test_placement"))
                .ToSequence<ReportAttributionStateCommand>();

            CommandBinder.Bind(_signals.SharingOff)
                .ToSequence<IAttributionService.Commands.SetThirdPartySharing>(false)
                .ToSequence<ReportAttributionStateCommand>();

            CommandBinder.Bind(_signals.GoogleDma)
                .ToSequence<IAttributionService.Commands.SetGoogleDma>(new GoogleDmaVO(true, true, false))
                .ToSequence<ReportAttributionStateCommand>();

            CommandBinder.Bind(_signals.Initialize)
                .ToSequence<IAttributionService.Commands.Initialize>()
                .ToSequence<ReportAttributionStateCommand>();

            CommandBinder.Bind(_signals.ForgetDevice)
                .ToSequence<IAttributionService.Commands.ForgetDevice>()
                .ToSequence<ReportAttributionStateCommand>();

            CommandBinder.Bind(_signals.ReportState).ToSequence<ReportAttributionStateCommand>();
        }

        // The view may register before this Root's Setup or after its Launch, so the state is
        // reported from both places: here, and from the mediator when the view registers.
        public override void Launch()
        {
            base.Launch();

            _signals.ReportState.Dispatch();
        }
    }
}

#endif
