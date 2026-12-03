using System;
using UnityEngine;

namespace Modules.CrashReportingModule.Data.ValueObjects
{
    /// <summary>The module's settings, held by CD_CrashReporting.</summary>
    [Serializable]
    public class CrashReportingSettingsCVO
    {
        [Tooltip("Every Error and Assert line in Unity's log - every FlowLogger.LogError - goes out as a non-fatal.")]
        public bool ReportLoggedErrors = true;

        [Tooltip("Distinct non-fatals one session reports; an error logged every frame stops costing quota here.")]
        [Min(1)] public int SessionCap = 30;

        [Tooltip("Reports kept while the provider comes up; past it the oldest goes.")]
        [Min(1)] public int PendingCap = 50;
    }
}
