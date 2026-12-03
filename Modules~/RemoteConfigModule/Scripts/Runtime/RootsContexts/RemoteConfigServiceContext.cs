using FlowIoC.BaseModule.Contexts;
using Modules.RemoteConfigModule.Controllers;
using Modules.RemoteConfigModule.Models;
using Modules.RemoteConfigModule.Services;
using Modules.RemoteConfigModule.Signals;

namespace Modules.RemoteConfigModule.RootsContexts
{
    /// <summary>
    /// Declares the module and nothing else. The plug plugs itself in during Setup - from its own
    /// hosted context, listed on this Root - and Launch brings it up, reads the values an earlier
    /// launch activated, fetches and activates.
    /// </summary>
    public class RemoteConfigServiceContext : Context
    {
        private RemoteConfigInternalSignals _signals;

        public override void SignalBindings()
        {
            base.SignalBindings();

            InjectionBinderCrossContext.Bind<RemoteConfigSignals>();
            _signals = InjectionBinder.Bind<RemoteConfigInternalSignals>();
        }

        public override void InjectionBindings()
        {
            base.InjectionBindings();

            InjectionBinder.Bind<IRemoteConfigModel, RemoteConfigModel>();

            // The one type other modules reference directly, which is what makes this a Service.
            InjectionBinderCrossContext.Bind<IRemoteConfigService, RemoteConfigService>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();

            CommandBinder.Bind(_signals.Plug).ToSequence<PlugProviderCommand>();

            CommandBinder.Bind(_signals.Unplug).ToSequence<UnplugProviderCommand>();

            CommandBinder.Bind(_signals.Launched)
                .ToSequence<InitializeProviderCommand>()
                .ToSequence<RefreshActiveValuesCommand>()
                .ToSequence<FetchCommand>()
                .ToSequence<RefreshActiveValuesCommand>()
                .ToSequence<MarkFetchedCommand>();

            CommandBinder.Bind(_signals.FetchNow)
                .ToSequence<FetchNowCommand>()
                .ToSequence<RefreshActiveValuesCommand>()
                .ToSequence<ReportFetchDoneCommand>();
        }

        public override void Launch()
        {
            base.Launch();

            // Every Setup in the scene has run, so the plug that lives here has plugged.
            _signals.Launched.Dispatch();
        }
    }
}
