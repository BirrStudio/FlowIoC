#if UNITY_EDITOR

using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.ViewsMediators.Mediator;
using Modules.CrashReportingModule.CrashReportingTestModule.Signals;

namespace Modules.CrashReportingModule.CrashReportingTestModule.ViewsMediators
{
    public class CrashReportingTestMediator : IMediator
    {
        [Inject] private CrashReportingTestView _view { get; set; }

        [InjectSignal] private CrashReportingTestInternalSignals _signals { get; set; }

        public void OnRegister()
        {
            _view.OnLogError += LogError;
            _view.OnLogException += LogException;
            _view.OnBreadcrumb += Breadcrumb;
            _view.OnTestCrash += TestCrash;
            _view.OnAnswerProvider += AnswerProvider;
            _signals.StateChanged.AddListener(OnStateChanged);

            // The view may register after the Roots have launched, so the first report is asked for
            // here as well as from Launch, or the label could keep its placeholder.
            _signals.ReportState.Dispatch();
        }

        public void OnRemove()
        {
            _view.OnLogError -= LogError;
            _view.OnLogException -= LogException;
            _view.OnBreadcrumb -= Breadcrumb;
            _view.OnTestCrash -= TestCrash;
            _view.OnAnswerProvider -= AnswerProvider;
            _signals.StateChanged.RemoveListener(OnStateChanged);
        }

        private void LogError() => _signals.LogError.Dispatch();
        private void LogException() => _signals.LogException.Dispatch();
        private void Breadcrumb() => _signals.Breadcrumb.Dispatch();
        private void TestCrash() => _signals.TestCrash.Dispatch();
        private void AnswerProvider(bool ready) => _signals.AnswerProvider.Dispatch(ready);

        private void OnStateChanged(string text) => _view.SetStatus(text);
    }
}

#endif
