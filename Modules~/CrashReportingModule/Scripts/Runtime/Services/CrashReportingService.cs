using System;
using FlowIoC.BaseModule.Constructables;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.CrashReportingModule.Data.ValueObjects;
using Modules.CrashReportingModule.Models;
using Modules.CrashReportingModule.Signals;
using UnityEngine;

namespace Modules.CrashReportingModule.Services
{
    /// <summary>
    /// The surface hands every report to a command through the internal signals, so what is sent,
    /// queued or dropped is decided in a Command. It also listens to Unity's log from its
    /// PostConstruct - during the module's own binding pass, so the errors of every Root after it
    /// are caught - and turns each error line into a non-fatal report. Exceptions are left alone:
    /// the plugged SDK catches those itself and reports them as fatal.
    /// </summary>
    public class CrashReportingService : ICrashReportingService, IConstructable
    {
        [InjectSignal] private CrashReportingInternalSignals _signals { get; set; }
        [Inject] private ICrashReportingModel _model { get; set; }

        public bool IsPostConstructed { get; set; }
        public bool IsDeconstructed { get; set; }

        public void PostConstruct() => Application.logMessageReceived += OnLogMessage;

        public void Deconstruct() => Application.logMessageReceived -= OnLogMessage;

        public void LogException(Exception exception)
        {
            if (exception != null)
                _signals.Report.Dispatch(CrashReportVO.Of(exception));
        }

        public void Log(string message)
        {
            if (!string.IsNullOrEmpty(message))
                _signals.Report.Dispatch(CrashReportVO.Breadcrumb(message));
        }

        public void Plug(ICrashReportingProvider provider) => _signals.Plug.Dispatch(provider);

        public void Unplug(ICrashReportingProvider provider) => _signals.Unplug.Dispatch(provider);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public void CrashForTest(bool native) => _model.Provider.CrashForTest(native);
#endif

        private void OnLogMessage(string condition, string stackTrace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Assert)
                _signals.Report.Dispatch(CrashReportVO.LoggedError(new LoggedErrorException(condition, stackTrace)));
        }
    }
}
