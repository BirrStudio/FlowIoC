using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.CrashReportingModule.Data.ValueObjects;
using Modules.CrashReportingModule.Enums;
using Modules.CrashReportingModule.Models;

namespace Modules.CrashReportingModule.Controllers
{
    /// <summary>The provider has answered: what waited for it goes out, or is gone with a failed start.</summary>
    internal class FlushCrashReportsCommand : Command
    {
        [Inject] private ICrashReportingModel _model { get; set; }

        public override void Execute()
        {
            FlowLogger.Log($"Execute - FlushCrashReportsCommand | {_model.Provider.Name} {_model.State}");

            if (_model.State != CrashReportingState.Ready)
                return;

            foreach (CrashReportVO report in _model.TakePending())
                _model.Provider.Send(report);
        }
    }
}
