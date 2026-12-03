using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.CrashReportingModule.Models;
using Modules.CrashReportingModule.Services;

namespace Modules.CrashReportingModule.Controllers
{
    /// <summary>The plug's context is going away: its provider leaves the socket and nothing more is sent.</summary>
    internal class UnplugCrashProviderCommand : Command
    {
        [Inject] private ICrashReportingModel _model { get; set; }

        [SignalParam] private ICrashReportingProvider _provider { get; set; }

        public override void Execute()
        {
            if (_provider != null && _model.IsPlugged && ReferenceEquals(_model.Provider, _provider))
                _model.Unplug();
        }
    }
}
