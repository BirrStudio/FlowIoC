using Modules.AnalyticsModule.BirrAnalyticsModule.Data.ValueObjects;
using UnityEngine;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Data.UnityObjects
{
    /// <summary>
    /// The game's identity on Birr Projects and the plug's limits. Made by the game - its Game and
    /// Key are its own - and filed once, in AnalyticsServiceRoot's Shared Scriptables; the plug
    /// reads it through ISharedDataModel.
    /// </summary>
    [CreateAssetMenu(fileName = "CD_BirrAnalytics", menuName = "FlowIoC/BirrAnalyticsModule/Data/CD_BirrAnalytics")]
    public class CD_BirrAnalytics : ScriptableObject
    {
        public BirrAnalyticsSettingsCVO Settings = new();
    }
}
