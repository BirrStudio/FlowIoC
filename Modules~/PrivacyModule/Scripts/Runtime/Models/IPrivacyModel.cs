using Modules.ConsentModule.Shared.Data.ValueObjects;

namespace Modules.PrivacyModule.Models
{
    /// <summary>
    /// The player's privacy: the do-not-sell choice kept in SD_Privacy, which privacy buttons a
    /// consent answer calls for, when the consent form is due again, whether a deletion was left
    /// unfinished, and the scene a deletion reloads.
    /// </summary>
    internal interface IPrivacyModel
    {
        /// <summary>The US player opted out of the sale or sharing of their personal information.</summary>
        bool DoNotSell { get; }

        void SetDoNotSell(bool doNotSell);

        /// <summary>The web page where a player asks for deletion without the game; empty when the game set none.</summary>
        string DeleteDataUrl { get; }

        /// <summary>The scene a deletion loads; empty means the scene at build index 0.</summary>
        string ReloadSceneName { get; }

        /// <summary>
        /// Your Privacy Choices shows for a country in CD_Privacy.UsCountryCodes, in any case, and
        /// for an unknown one - a build without a consent provider reads no country, and a US player
        /// must still be able to opt out.
        /// </summary>
        bool ShowsUsChoices(string countryCode);

        /// <summary>
        /// True when this answer has no consent where one is required - the state right after a
        /// deletion - and the form has not been asked for yet this session. Asking spends it: a form
        /// that fails or is closed unanswered is not asked for again until the next launch.
        /// </summary>
        bool TakeConsentFormRequest(ConsentVO consent);

        /// <summary>Writes into RD_Privacy what this consent answer means for a settings screen: whether Your Privacy Choices shows.</summary>
        void PublishConsent(ConsentVO consent);

        /// <summary>A deletion started and did not finish; read from PlayerPrefs every time.</summary>
        bool IsDeletePending { get; }

        /// <summary>Written and flushed to disk before anything is deleted.</summary>
        void MarkDeletePending();

        void ClearDeletePending();
    }
}
