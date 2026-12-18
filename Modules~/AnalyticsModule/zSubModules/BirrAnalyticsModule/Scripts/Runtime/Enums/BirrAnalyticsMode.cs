namespace Modules.AnalyticsModule.BirrAnalyticsModule.Enums
{
    /// <summary>
    /// How the plug collects, decided from the consent signal on the device. Normal carries the
    /// pseudonymous install_id; Aggregate carries no identity and sends four events only.
    /// </summary>
    public enum BirrAnalyticsMode
    {
        Normal = 0,
        Aggregate = 1
    }
}
