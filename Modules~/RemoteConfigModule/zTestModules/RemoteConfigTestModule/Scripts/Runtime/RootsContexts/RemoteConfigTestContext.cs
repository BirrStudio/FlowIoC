#if UNITY_EDITOR

using FlowIoC.BaseModule.Contexts;
using Modules.RemoteConfigModule.RemoteConfigTestModule.Controllers;
using Modules.RemoteConfigModule.RemoteConfigTestModule.Signals;
using Modules.RemoteConfigModule.RemoteConfigTestModule.ViewsMediators;
using Modules.RemoteConfigModule.Services;
using Modules.RemoteConfigModule.Signals;

namespace Modules.RemoteConfigModule.RemoteConfigTestModule.RootsContexts
{
    /// <summary>
    /// The scene runs RemoteConfigServiceRoot with no plug and CD_RemoteConfig_Test filed, so the
    /// label shows the editor values the way a game reads them. Fetch now is the shipped step,
    /// bound the way a game binds it; with no plug it ends NoProvider at once.
    /// </summary>
    public class RemoteConfigTestContext : Context
    {
        private RemoteConfigTestInternalSignals _signals;

        public override void SignalBindings()
        {
            base.SignalBindings();
            _signals = InjectionBinder.Bind<RemoteConfigTestInternalSignals>();
        }

        public override void MediationBindings()
        {
            base.MediationBindings();
            MediationBinder.Bind<RemoteConfigTestView>().To<RemoteConfigTestMediator>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();

            CommandBinder.Bind(_signals.FetchNow)
                .ToSequence<IRemoteConfigService.Commands.FetchNow>()
                .ToSequence<ReportRemoteConfigStateCommand>();

            CommandBinder.Bind(_signals.ReportState).ToSequence<ReportRemoteConfigStateCommand>();
        }

        // A test-only liberty: the test context hears the module's Outgoing here, the one phase
        // that may reach across modules, so the label follows every activation.
        public override void Setup()
        {
            base.Setup();

            RemoteConfigSignals remoteConfig = InjectionBinderCrossContext.GetInstance<RemoteConfigSignals>();

            if (remoteConfig == null)
                return;

            remoteConfig.Outgoing.Activated.AddListener(() => _signals.ReportState.Dispatch());
            remoteConfig.Outgoing.Fetched.AddListener(_ => _signals.ReportState.Dispatch());
        }

        public override void Launch()
        {
            base.Launch();
            _signals.ReportState.Dispatch();
        }
    }
}

#endif
