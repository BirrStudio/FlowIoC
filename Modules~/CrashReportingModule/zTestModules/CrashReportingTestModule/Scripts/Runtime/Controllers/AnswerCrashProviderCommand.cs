#if UNITY_EDITOR

using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.CrashReportingModule.CrashReportingTestModule.Services;

namespace Modules.CrashReportingModule.CrashReportingTestModule.Controllers
{
    /// <summary>Answers the recording provider's held start, ready or failed.</summary>
    public class AnswerCrashProviderCommand : Command
    {
        [Inject] private RecordingCrashReportingProvider _provider { get; set; }

        [SignalParam] private bool _ready { get; set; }

        public override void Execute() => _provider.Answer(_ready);
    }
}

#endif
