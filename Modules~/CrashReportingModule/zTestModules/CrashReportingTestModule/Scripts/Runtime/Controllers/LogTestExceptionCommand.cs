#if UNITY_EDITOR

using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.CrashReportingModule.Services;

namespace Modules.CrashReportingModule.CrashReportingTestModule.Controllers
{
    /// <summary>A fault the game catches and keeps quiet about, handed to the service.</summary>
    public class LogTestExceptionCommand : Command
    {
        [Inject] private ICrashReportingService _crashReporting { get; set; }

        public override void Execute()
        {
            try
            {
                throw new InvalidOperationException("Test exception - caught on purpose by the Crash Reporting test scene.");
            }
            catch (InvalidOperationException exception)
            {
                _crashReporting.LogException(exception);
            }
        }
    }
}

#endif
