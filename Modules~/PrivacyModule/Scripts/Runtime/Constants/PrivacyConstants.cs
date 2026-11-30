namespace Modules.PrivacyModule.Constants
{
    internal static class PrivacyConstants
    {
        /// <summary>
        /// The PlayerPrefs key that says a deletion started and has not finished. It lives outside
        /// the save file because the save file is one of the things deleted.
        /// </summary>
        public const string DELETE_PENDING_KEY = "privacy.delete_pending";

        /// <summary>The name SD_Privacy is filed under on LocalSaveServiceRoot, and saved by.</summary>
        public const string SAVE = "SD_Privacy";
    }
}
