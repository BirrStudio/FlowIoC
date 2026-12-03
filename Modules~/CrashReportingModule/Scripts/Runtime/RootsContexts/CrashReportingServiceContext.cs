using FlowIoC.BaseModule.Contexts;
using Modules.CrashReportingModule.Controllers;
using Modules.CrashReportingModule.Models;
using Modules.CrashReportingModule.Services;
using Modules.CrashReportingModule.Signals;

namespace Modules.CrashReportingModule.RootsContexts
{
    /// <summary>
    /// Declares the module and nothing else. A plug puts its provider in the socket during Setup -
    /// from its own hosted context, listed on this Root - and Launch brings it up; every report the
    /// service takes before that waits in the model.
    /// </summary>
    public class CrashReportingServiceContext : Context
    {
        private CrashReportingInternalSignals _signals;

        public override void SignalBindings()
        {
            base.SignalBindings();

            _signals = InjectionBinder.Bind<CrashReportingInternalSignals>();
        }

        public override void InjectionBindings()
        {
            base.InjectionBindings();

            InjectionBinder.Bind<ICrashReportingModel, CrashReportingModel>();

            // The one type other modules reference directly, which is what makes this a Service.
            InjectionBinderCrossContext.Bind<ICrashReportingService, CrashReportingService>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();

            CommandBinder.Bind(_signals.Plug).ToSequence<PlugCrashProviderCommand>();

            CommandBinder.Bind(_signals.Unplug).ToSequence<UnplugCrashProviderCommand>();

            CommandBinder.Bind(_signals.Initialize)
                .ToSequence<InitializeCrashReportingCommand>()
                .ToSequence<FlushCrashReportsCommand>();

            CommandBinder.Bind(_signals.Report).ToSequence<ReportCrashCommand>();
        }

        public override void Launch()
        {
            base.Launch();

            // Every Setup in the scene has run, so the plug listed on this Root has plugged.
            _signals.Initialize.Dispatch();
        }
    }
}
