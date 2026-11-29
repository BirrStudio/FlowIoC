namespace Modules.AttributionModule.Data.ValueObjects
{
    /// <summary>
    /// Google's Digital Markets Act flags, which attribution SDKs pass on for players in the EEA:
    /// whether the player is in the EEA, and their consent to personalised ads and to their data
    /// being sent to Google for ads. A Connector builds it from the consent module's answer.
    /// </summary>
    public readonly struct GoogleDmaVO
    {
        public readonly bool Eea;
        public readonly bool AdPersonalization;
        public readonly bool AdUserData;

        public GoogleDmaVO(bool eea, bool adPersonalization, bool adUserData)
        {
            Eea = eea;
            AdPersonalization = adPersonalization;
            AdUserData = adUserData;
        }

        public override string ToString() =>
            $"eea={Bit(Eea)} ad_personalization={Bit(AdPersonalization)} ad_user_data={Bit(AdUserData)}";

        private static string Bit(bool value) => value ? "1" : "0";
    }
}
