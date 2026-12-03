#if UNITY_EDITOR

using System.Text;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.CrashReportingModule.CrashReportingTestModule.Services;
using Modules.CrashReportingModule.CrashReportingTestModule.Signals;

namespace Modules.CrashReportingModule.CrashReportingTestModule.Controllers
{
    /// <summary>What the recording provider received, as the lines the label shows.</summary>
    public class ReportCrashReportingStateCommand : Command
    {
        private const int LAST_REPORTS_SHOWN = 6;

        [Inject] private RecordingCrashReportingProvider _provider { get; set; }
        [InjectSignal] private CrashReportingTestInternalSignals _signals { get; set; }

        public override void Execute()
        {
            var text = new StringBuilder();
            text.Append("Recording holds the answer: ").Append(_provider.IsHoldingTheAnswer ? "yes - reports queue" : "no").Append('\n');
            text.Append("Recording received: ").Append(_provider.Sent.Count).Append(" report(s)").Append('\n');

            int first = _provider.Sent.Count > LAST_REPORTS_SHOWN ? _provider.Sent.Count - LAST_REPORTS_SHOWN : 0;

            for (int i = first; i < _provider.Sent.Count; i++)
                text.Append("  ").Append(_provider.Sent[i]).Append('\n');

            _signals.StateChanged.Dispatch(text.ToString());
        }
    }
}

#endif
