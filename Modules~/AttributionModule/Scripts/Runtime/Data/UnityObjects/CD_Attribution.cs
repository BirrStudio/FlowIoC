using Modules.AttributionModule.Data.ValueObjects;
using UnityEngine;

namespace Modules.AttributionModule.Data.UnityObjects
{
    /// <summary>
    /// The module's settings, filed on AttributionServiceRoot's adapter under CD_Attribution. The
    /// shipped asset carries the defaults; a game edits it in place, or files a copy.
    /// </summary>
    [CreateAssetMenu(fileName = "CD_Attribution", menuName = "FlowIoC/AttributionModule/Data/CD_Attribution")]
    public class CD_Attribution : ScriptableObject
    {
        public AttributionSettingsCVO Settings = new();
    }
}
