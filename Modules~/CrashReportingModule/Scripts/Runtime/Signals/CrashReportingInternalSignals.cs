using FlowIoC.BaseModule.Signals;
using Modules.CrashReportingModule.Data.ValueObjects;
using Modules.CrashReportingModule.Services;

namespace Modules.CrashReportingModule.Signals
{
    /// <summary>
    /// What the module says to its own commands. The module has no public holder: its interface is
    /// the whole surface.
    /// </summary>
    internal class CrashReportingInternalSignals : ISignalHolder
    {
        public Signal<ICrashReportingProvider> Plug = new();

        public Signal<ICrashReportingProvider> Unplug = new();

        /// <summary>Launch: bring the provider up, then send what waited for it.</summary>
        public Signal Initialize = new();

        /// <summary>A report from the service: sent, queued or dropped. Runs for every error line, so it logs nothing.</summary>
        public Signal<CrashReportVO> Report = new(hideCommandLog: true);
    }
}
