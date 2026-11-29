namespace Modules.ConsentModule.Services
{
    /// <summary>
    /// A consent provider that knows the country the player is in - MAX reports it at init. After
    /// each answer the module reads it into ConsentVO.CountryCode, so a game can show a choice only
    /// one country's law asks for, such as the US "Your Privacy Choices" button.
    /// </summary>
    public interface ICountryConsentProvider : IConsentProvider
    {
        /// <summary>The ISO 3166 alpha-2 code as the SDK reports it - "US", "DE" - or empty when unknown.</summary>
        string ReadCountryCode();
    }
}
