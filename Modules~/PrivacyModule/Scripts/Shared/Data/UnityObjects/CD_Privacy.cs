using System.Collections.Generic;
using UnityEngine;

namespace Modules.PrivacyModule.Shared.Data.UnityObjects
{
    /// <summary>
    /// The privacy settings a game sets once: where a player asks for deletion on the web, which
    /// countries get the US Your Privacy Choices button, and which scene a deletion reloads.
    /// Filed as shared on PrivacySystemRoot.
    /// </summary>
    [CreateAssetMenu(fileName = "CD_Privacy", menuName = "FlowIoC/PrivacyModule/Data/CD_Privacy")]
    public class CD_Privacy : ScriptableObject
    {
        [Tooltip("The web page where a player asks for their data to be deleted without the game. Empty opens nothing and warns.")]
        public string DeleteDataUrl = "";

        [Tooltip("ISO country codes, as the consent provider reports them, whose players get Your Privacy Choices (do not sell or share).")]
        public List<string> UsCountryCodes = new() {"US"};

        [Tooltip("The scene a deletion loads, in single mode, so every module starts as on a first launch. Empty loads the scene at build index 0.")]
        public string ReloadSceneName = "";
    }
}
