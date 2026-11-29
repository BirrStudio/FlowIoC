using FlowIoC.BaseModule.Contexts;
using Modules.AttributionModule.Controllers;
using Modules.AttributionModule.Models;
using Modules.AttributionModule.Services;
using Modules.AttributionModule.Signals;

namespace Modules.AttributionModule.RootsContexts
{
    /// <summary>
    /// Declares the module and nothing else. The plug plugs itself in during Setup - from its own
    /// hosted context, listed on this Root - and Launch asks whether to start; from then on each
    /// call the service takes reads below in the order it runs.
    /// </summary>
    public class AttributionServiceContext : Context
    {
        private AttributionInternalSignals _signals;

        public override void SignalBindings()
        {
            base.SignalBindings();

            _signals = InjectionBinder.Bind<AttributionInternalSignals>();
        }

        public override void InjectionBindings()
        {
            base.InjectionBindings();

            InjectionBinder.Bind<IAttributionModel, AttributionModel>();

            // The one type other modules reference directly, which is what makes this a Service.
            InjectionBinderCrossContext.Bind<IAttributionService, AttributionService>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();

            CommandBinder.Bind(_signals.Plug)
                .ToSequence<PlugProviderCommand>()
                .ToSequence<InitializeProviderCommand>();

            CommandBinder.Bind(_signals.Unplug).ToSequence<UnplugProviderCommand>();

            CommandBinder.Bind(_signals.Launched)
                .ToSequence<RequestInitializeOnLaunchCommand>()
                .ToSequence<InitializeProviderCommand>();

            CommandBinder.Bind(_signals.Initialize)
                .ToSequence<RequestInitializeCommand>()
                .ToSequence<InitializeProviderCommand>();

            CommandBinder.Bind(_signals.ProviderReady).ToSequence<MarkProviderReadyCommand>();

            CommandBinder.Bind(_signals.TrackEvent).ToSequence<TrackEventCommand>();

            CommandBinder.Bind(_signals.TrackAdRevenue).ToSequence<TrackAdRevenueCommand>();

            CommandBinder.Bind(_signals.SetThirdPartySharing).ToSequence<SetThirdPartySharingCommand>();

            CommandBinder.Bind(_signals.SetGoogleDma).ToSequence<SetGoogleDmaCommand>();

            CommandBinder.Bind(_signals.ForgetDevice).ToSequence<ForgetDeviceCommand>();
        }

        public override void Launch()
        {
            base.Launch();

            // Every Setup in the scene has run, so the plug that lives here has plugged.
            _signals.Launched.Dispatch();
        }
    }
}
