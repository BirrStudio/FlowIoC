#if UNITY_EDITOR || DEVELOPMENT_BUILD
using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;

namespace Modules.CrashReportingModule.Services
{
    public partial interface ICrashReportingService
    {
        public static partial class Commands
        {
            /// <summary>
            /// The Device Debugger's buttons that crash the game on purpose: false throws an
            /// uncaught exception (a fatal from managed code), true aborts the process (a native
            /// crash, which needs the uploaded symbols to read). The SDK sends the report on the
            /// next launch. Compiled only in the Editor and a Development Build, so a release build
            /// has neither the step nor the button.
            /// </summary>
            [DebugOption("Crash Reporting", "Test crash (exception)", Argument = false)]
            [DebugOption("Crash Reporting", "Test crash (native)", Argument = true)]
            public class TestCrash : Command<bool>
            {
                [Inject] private ICrashReportingService _crashReporting { get; set; }

                public override void Execute(bool native) => _crashReporting.CrashForTest(native);
            }
        }
    }
}
#endif
