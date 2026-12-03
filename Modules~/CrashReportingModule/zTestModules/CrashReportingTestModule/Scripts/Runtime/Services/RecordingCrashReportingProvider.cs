#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using FlowIoC.ConsoleModule;
using Modules.CrashReportingModule.Data.ValueObjects;
using Modules.CrashReportingModule.Services;

namespace Modules.CrashReportingModule.CrashReportingTestModule.Services
{
    /// <summary>
    /// The test scene's provider, and the sample of a game's own: records every report, logs each on
    /// this module's channel, and holds its Initialize callback until a button answers - so the
    /// queue and the flush are watched in the Flow Console.
    /// </summary>
    public class RecordingCrashReportingProvider : ICrashReportingProvider
    {
        private Action<bool> _pendingReady;

        public readonly List<CrashReportVO> Sent = new();

        public string Name => "Recording";

        public bool IsHoldingTheAnswer => _pendingReady != null;

        public void Initialize(Action<bool> ready)
        {
            _pendingReady = ready;
            FlowLogger.Log("Initialize - holding the answer until Provider ready or Provider failed is pressed.");
        }

        /// <summary>Answers the held callback; nothing waiting is a plain log.</summary>
        public void Answer(bool ready)
        {
            Action<bool> pending = _pendingReady;
            _pendingReady = null;

            if (pending == null)
            {
                FlowLogger.Log($"Answer - nothing is waiting for {ready}.");
                return;
            }

            pending(ready);
        }

        public void Send(CrashReportVO report)
        {
            Sent.Add(report);
            FlowLogger.Log("Recording - " + report);
        }

        public void CrashForTest(bool native) =>
            FlowLogger.Log($"Recording - CrashForTest({(native ? "native" : "exception")}); a real provider crashes here.");
    }
}

#endif
