using Modules.AnalyticsModule.Data.ValueObjects;
using UnityEngine;

namespace Modules.AnalyticsModule.Data.UnityObjects
{
    /// <summary>
    /// The module's settings, filed on AnalyticsServiceRoot's adapter under CD_Analytics. The shipped
    /// asset carries the defaults; a game edits it in place, or files a copy.
    /// </summary>
    [CreateAssetMenu(fileName = "CD_Analytics", menuName = "FlowIoC/AnalyticsModule/Data/CD_Analytics")]
    public class CD_Analytics : ScriptableObject
    {
        public AnalyticsSettingsCVO Settings = new();
    }
}
