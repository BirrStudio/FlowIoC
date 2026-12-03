using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.CrashReportingModule.Models;
using Modules.CrashReportingModule.Services;

namespace Modules.CrashReportingModule.Controllers
{
    /// <summary>
    /// A provider into the socket. One SDK reports crashes, so a second plug replaces the first; a
    /// plug after Launch comes too late, because the provider that started is the one reporting.
    /// Warnings, never errors: an error line here would come straight back as a report.
    /// </summary>
    internal class PlugCrashProviderCommand : Command
    {
        [Inject] private ICrashReportingModel _model { get; set; }

        [SignalParam] private ICrashReportingProvider _provider { get; set; }

        public override void Execute()
        {
            if (_provider == null)
            {
                FlowLogger.LogWarning("Plug - a null provider was handed in; nothing plugged.");
                return;
            }

            if (_model.IsLaunched)
            {
                FlowLogger.LogWarning($"Plug - '{_provider.Name}' came after Launch; '{_model.Provider.Name}' keeps reporting. Plug in Setup.");
                return;
            }

            if (_model.IsPlugged)
                FlowLogger.LogWarning($"Plug - '{_provider.Name}' replaces '{_model.Provider.Name}'; one provider reports crashes.");

            _model.Plug(_provider);
            FlowLogger.Log($"Plug - {_provider.Name}");
        }
    }
}
