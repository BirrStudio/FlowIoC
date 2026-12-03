using System.Collections.Generic;
using FlowIoC.BaseModule.Adapters;
using FlowIoC.BaseModule.Constructables;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.CrashReportingModule.Data.UnityObjects;
using Modules.CrashReportingModule.Data.ValueObjects;
using Modules.CrashReportingModule.Enums;
using Modules.CrashReportingModule.RootsContexts;
using Modules.CrashReportingModule.Services;
using UnityEngine;

namespace Modules.CrashReportingModule.Models
{
    /// <summary>
    /// PostConstruct takes CD_CrashReporting off the Root's adapter; a Root without the adapter or
    /// the asset keeps the defaults.
    /// </summary>
    internal class CrashReportingModel : ICrashReportingModel, IConstructable
    {
        [Inject(nameof(CrashReportingServiceContext))] private GameObject _root { get; set; }

        private readonly Queue<CrashReportVO> _pending = new();
        private readonly HashSet<string> _reported = new();
        private readonly ICrashReportingProvider _fallback = new LogCrashReportingProvider();
        private ICrashReportingProvider _plugged;

        public bool IsPostConstructed { get; set; }

        public bool IsDeconstructed { get; set; }

        public CrashReportingSettingsCVO Settings { get; private set; } = new();

        public ICrashReportingProvider Provider => _plugged ?? _fallback;

        public bool IsPlugged => _plugged != null;

        public bool IsLaunched { get; private set; }

        public CrashReportingState State { get; private set; } = CrashReportingState.Starting;

        public void PostConstruct()
        {
            RootAdapter adapter = _root != null ? _root.GetComponent<RootAdapter>() : null;
            CD_CrashReporting asset = adapter != null ? adapter.GetScriptable<CD_CrashReporting>() : null;

            if (asset == null)
            {
                FlowLogger.Log("Settings - no CD_CrashReporting on CrashReportingServiceRoot's adapter; the defaults hold.");
                return;
            }

            ApplySettings(asset.Settings);
        }

        /// <summary>The settings to hold; null keeps the defaults. Internal so a test sets them without an adapter.</summary>
        internal void ApplySettings(CrashReportingSettingsCVO settings)
        {
            if (settings != null)
                Settings = settings;
        }

        public void Plug(ICrashReportingProvider provider) => _plugged = provider;

        public void Unplug()
        {
            _plugged = null;
            MarkFailed();
        }

        public void MarkLaunched() => IsLaunched = true;

        public void MarkReady() => State = CrashReportingState.Ready;

        public void MarkFailed()
        {
            State = CrashReportingState.Failed;
            _pending.Clear();
        }

        public bool Accept(CrashReportVO report)
        {
            if (report.Exception == null)
                return true;

            if (_reported.Count >= Settings.SessionCap)
                return false;

            return _reported.Add(report.Key);
        }

        public void Enqueue(CrashReportVO report)
        {
            if (_pending.Count >= Settings.PendingCap)
                _pending.Dequeue();

            _pending.Enqueue(report);
        }

        public IReadOnlyList<CrashReportVO> TakePending()
        {
            var taken = new List<CrashReportVO>(_pending);
            _pending.Clear();
            return taken;
        }
    }
}
