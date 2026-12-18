namespace Modules.AnalyticsModule.BirrAnalyticsModule.Data.ValueObjects
{
    /// <summary>
    /// The IAB TCF answer a consent form left on the device. GdprApplies is -1 when the key is
    /// absent; PurposeConsents is the form's '0'/'1' string, purpose 1 first, empty when absent.
    /// </summary>
    public readonly struct BirrTcfVO
    {
        public readonly int GdprApplies;
        public readonly string PurposeConsents;

        public BirrTcfVO(int gdprApplies, string purposeConsents)
        {
            GdprApplies = gdprApplies;
            PurposeConsents = purposeConsents ?? string.Empty;
        }
    }
}
