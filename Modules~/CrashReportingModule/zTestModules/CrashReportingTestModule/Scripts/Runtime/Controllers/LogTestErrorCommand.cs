#if UNITY_EDITOR

using FlowIoC.BaseModule.Controller;
using FlowIoC.ConsoleModule;

namespace Modules.CrashReportingModule.CrashReportingTestModule.Controllers
{
    /// <summary>A caught fault logged the way a game logs one: the service reports it with nothing else to call. Pressed twice, the second is the same fault and is dropped.</summary>
    public class LogTestErrorCommand : Command
    {
        public override void Execute() => FlowLogger.LogError("Test error - logged on purpose by the Crash Reporting test scene.");
    }
}

#endif
