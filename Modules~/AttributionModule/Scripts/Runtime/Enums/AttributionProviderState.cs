namespace Modules.AttributionModule.Enums
{
    /// <summary>Where the one plugged provider is. None until a plug lands. Each value keeps its number.</summary>
    public enum AttributionProviderState
    {
        None = 0,
        Plugged = 1,
        Initializing = 2,
        Ready = 3,
        Failed = 4
    }
}
