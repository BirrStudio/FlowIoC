using UnityEngine;

namespace Modules.PrivacyModule.Data.UnityObjects
{
    /// <summary>
    /// The player's privacy choices. Local Save restores it before any module binds, filed on
    /// LocalSaveServiceRoot as "SD_Privacy", and PrivacyModel reads it off its own Root adapter.
    /// Delete my data resets it with the rest of the save.
    /// </summary>
    [CreateAssetMenu(fileName = "SD_Privacy", menuName = "FlowIoC/PrivacyModule/Data/SD_Privacy")]
    public class SD_Privacy : ScriptableObject
    {
        [Tooltip("The US player chose Do not sell or share my personal information. Applied before any SDK starts.")]
        public bool DoNotSell;
    }
}
