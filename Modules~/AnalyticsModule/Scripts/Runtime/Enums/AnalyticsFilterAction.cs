namespace Modules.AnalyticsModule.Enums
{
    /// <summary>
    /// What a filter rule in CD_Analytics does to the events it matches, for its one provider.
    /// Exclude: a matching event does not go to it. IncludeOnly: once a provider has one, only
    /// events matching one of its IncludeOnly rules go to it. Exclude wins over IncludeOnly.
    /// </summary>
    public enum AnalyticsFilterAction
    {
        Exclude = 0,
        IncludeOnly = 1
    }
}
