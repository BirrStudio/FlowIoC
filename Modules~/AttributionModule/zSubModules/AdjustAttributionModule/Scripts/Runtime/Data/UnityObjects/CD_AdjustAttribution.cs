using Modules.AttributionModule.AdjustAttributionModule.Data.ValueObjects;
using UnityEngine;

namespace Modules.AttributionModule.AdjustAttributionModule.Data.UnityObjects
{
    /// <summary>
    /// The Adjust plug's settings: the app tokens, the release environment, the ATT wait and the
    /// event tokens. Filled by the game and filed once, in AttributionServiceRoot's Shared
    /// Scriptables; the plug reads it through ISharedDataModel.
    /// </summary>
    [CreateAssetMenu(fileName = "CD_AdjustAttribution", menuName = "FlowIoC/AdjustAttributionModule/Data/CD_AdjustAttribution")]
    public class CD_AdjustAttribution : ScriptableObject
    {
        public AdjustAttributionSettingsCVO Settings = new();
    }
}
