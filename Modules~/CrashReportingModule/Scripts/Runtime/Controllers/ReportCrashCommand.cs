using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.CrashReportingModule.Data.ValueObjects;
using Modules.CrashReportingModule.Enums;
using Modules.CrashReportingModule.Models;

namespace Modules.CrashReportingModule.Controllers
{
    /// <summary>
    /// One report: an error line is dropped when the settings switch them off, a fault this session
    /// already reported is dropped, the rest go out once the provider is up, wait while it starts,
    /// and are dropped once it failed to. It logs nothing of its own on purpose - it runs for every
    /// error line, and a line about it would be one more.
    /// </summary>
    internal class ReportCrashCommand : Command
    {
        [Inject] private ICrashReportingModel _model { get; set; }

        [SignalParam] private CrashReportVO _report { get; set; }

        public override void Execute()
        {
            if (_report == null)
                return;

            if (_report.IsLoggedError && !_model.Settings.ReportLoggedErrors)
                return;

            if (!_model.Accept(_report))
                return;

            switch (_model.State)
            {
                case CrashReportingState.Ready:
                    _model.Provider.Send(_report);
                    break;

                case CrashReportingState.Starting:
                    _model.Enqueue(_report);
                    break;

                case CrashReportingState.Failed:
                    break;
            }
        }
    }
}
