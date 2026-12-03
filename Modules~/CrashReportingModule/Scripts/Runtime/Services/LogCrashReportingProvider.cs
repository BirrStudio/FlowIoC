using System;
using FlowIoC.ConsoleModule;
using Modules.CrashReportingModule.Data.ValueObjects;

namespace Modules.CrashReportingModule.Services
{
    /// <summary>
    /// What answers when no plug is listed on the Root. In the Editor every report is a log line
    /// and a test crash is a log line rather than the Editor going down with it; in a player
    /// nothing is sent, and the start says so once.
    /// </summary>
    internal class LogCrashReportingProvider : ICrashReportingProvider
    {
        public string Name => "Log";

        public void Initialize(Action<bool> ready)
        {
#if UNITY_EDITOR
            FlowLogger.Log("Initialize - no plug listed on CrashReportingServiceRoot; the Editor logs what would be sent.");
            ready(true);
#else
            FlowLogger.LogWarning("Initialize - no plug listed on CrashReportingServiceRoot; crashes are not reported.");
            ready(false);
#endif
        }

        public void Send(CrashReportVO report) => FlowLogger.Log($"Send - would send a {report}");

        public void CrashForTest(bool native) =>
            FlowLogger.Log($"CrashForTest - would crash ({(native ? "native" : "exception")}); a plugged SDK in a device build does.");
    }
}
