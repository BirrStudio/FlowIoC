using Modules.CrashReportingModule.Data.ValueObjects;
using UnityEngine;

namespace Modules.CrashReportingModule.Data.UnityObjects
{
    /// <summary>
    /// The module's settings, filed on CrashReportingServiceRoot's adapter under CD_CrashReporting.
    /// The shipped asset carries the defaults; a game edits it in place, or files a copy.
    /// </summary>
    [CreateAssetMenu(fileName = "CD_CrashReporting", menuName = "FlowIoC/CrashReportingModule/Data/CD_CrashReporting")]
    public class CD_CrashReporting : ScriptableObject
    {
        public CrashReportingSettingsCVO Settings = new();
    }
}
