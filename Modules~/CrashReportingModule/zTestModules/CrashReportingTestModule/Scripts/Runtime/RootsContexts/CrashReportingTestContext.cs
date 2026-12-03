#if UNITY_EDITOR

using FlowIoC.BaseModule.Contexts;
using Modules.CrashReportingModule.CrashReportingTestModule.Controllers;
using Modules.CrashReportingModule.CrashReportingTestModule.Signals;
using Modules.CrashReportingModule.CrashReportingTestModule.ViewsMediators;
using Modules.CrashReportingModule.Services;

namespace Modules.CrashReportingModule.CrashReportingTestModule.RootsContexts
{
    /// <summary>
    /// Every button is a flow that ends by re-reading the state, so the label always shows what the
    /// recording provider received. The test crash is the shipped step, bound the way a game binds
    /// it; the error, the exception and the breadcrumb are Commands, the way a game writes them.
    /// </summary>
    public class CrashReportingTestContext : Context
    {
        private CrashReportingTestInternalSignals _signals;

        public override void SignalBindings()
        {
            base.SignalBindings();

            _signals = InjectionBinder.Bind<CrashReportingTestInternalSignals>();
        }

        public override void MediationBindings()
        {
            base.MediationBindings();

            MediationBinder.Bind<CrashReportingTestView>().To<CrashReportingTestMediator>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();

            CommandBinder.Bind(_signals.LogError)
                .ToSequence<LogTestErrorCommand>()
                .ToSequence<ReportCrashReportingStateCommand>();

            CommandBinder.Bind(_signals.LogException)
                .ToSequence<LogTestExceptionCommand>()
                .ToSequence<ReportCrashReportingStateCommand>();

            CommandBinder.Bind(_signals.Breadcrumb)
                .ToSequence<LogTestBreadcrumbCommand>()
                .ToSequence<ReportCrashReportingStateCommand>();

            CommandBinder.Bind(_signals.TestCrash)
                .ToSequence<ICrashReportingService.Commands.TestCrash>(false)
                .ToSequence<ReportCrashReportingStateCommand>();

            CommandBinder.Bind(_signals.AnswerProvider)
                .ToSequence<AnswerCrashProviderCommand>()
                .ToSequence<ReportCrashReportingStateCommand>();

            CommandBinder.Bind(_signals.ReportState).ToSequence<ReportCrashReportingStateCommand>();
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
