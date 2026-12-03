#if UNITY_EDITOR

using FlowIoC.BaseModule.Signals;

namespace Modules.CrashReportingModule.CrashReportingTestModule.Signals
{
    public class CrashReportingTestInternalSignals : ISignalHolder
    {
        public Signal LogError = new();
        public Signal LogException = new();
        public Signal Breadcrumb = new();
        public Signal TestCrash = new();
        public Signal<bool> AnswerProvider = new();
        public Signal ReportState = new();
        public Signal<string> StateChanged = new();
    }
}

#endif
