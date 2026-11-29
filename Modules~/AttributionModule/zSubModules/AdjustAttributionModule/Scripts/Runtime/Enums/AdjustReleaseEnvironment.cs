namespace Modules.AttributionModule.AdjustAttributionModule.Enums
{
    /// <summary>Which Adjust environment a release build reports to. The Editor and a Development Build always use Sandbox. Each value keeps its number.</summary>
    public enum AdjustReleaseEnvironment
    {
        Production = 0,
        Sandbox = 1
    }
}
