using Modules.RemoteConfigModule.Data.ValueObjects;
using UnityEngine;

namespace Modules.RemoteConfigModule.Data.UnityObjects
{
    /// <summary>
    /// The module's settings, filed on RemoteConfigServiceRoot's adapter under CD_RemoteConfig.
    /// The shipped asset carries the defaults; a game edits it in place.
    /// </summary>
    [CreateAssetMenu(fileName = "CD_RemoteConfig", menuName = "FlowIoC/RemoteConfigModule/Data/CD_RemoteConfig")]
    public class CD_RemoteConfig : ScriptableObject
    {
        public RemoteConfigSettingsCVO Settings = new();
    }
}
