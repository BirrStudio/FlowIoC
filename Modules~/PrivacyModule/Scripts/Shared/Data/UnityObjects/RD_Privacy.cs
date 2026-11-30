using UnityEngine;

namespace Modules.PrivacyModule.Shared.Data.UnityObjects
{
    /// <summary>
    /// The privacy state other modules read: a settings screen when it opens, the consent hand-over
    /// to Analytics. PrivacySystemRoot files it as shared; the Privacy module rewrites it when
    /// consent is resolved and when the do-not-sell choice changes. A reader only reads. Nothing
    /// here is serialized: it is written every Play.
    /// </summary>
    [CreateAssetMenu(fileName = "RD_Privacy", menuName = "FlowIoC/PrivacyModule/Data/RD_Privacy")]
    public class RD_Privacy : ScriptableObject
    {
        /// <summary>Whether a settings screen shows Your Privacy Choices: the player's country is a US one, or unknown.</summary>
        public bool ShowUsChoices { get; set; }

        /// <summary>The player opted out of selling and sharing: the consent hand-over to Analytics then denies ad personalization.</summary>
        public bool DoNotSell { get; set; }
    }
}
