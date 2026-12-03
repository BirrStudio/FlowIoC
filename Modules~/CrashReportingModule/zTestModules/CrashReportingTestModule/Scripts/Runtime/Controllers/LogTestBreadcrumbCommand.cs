#if UNITY_EDITOR

using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.CrashReportingModule.Services;

namespace Modules.CrashReportingModule.CrashReportingTestModule.Controllers
{
    /// <summary>A breadcrumb: what the player did last, shown beside the next report.</summary>
    public class LogTestBreadcrumbCommand : Command
    {
        [Inject] private ICrashReportingService _crashReporting { get; set; }

        public override void Execute() => _crashReporting.Log("Breadcrumb - the test scene's button was pressed.");
    }
}

#endif
