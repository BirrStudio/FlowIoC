namespace Modules.AnalyticsModule.Enums
{
    /// <summary>
    /// What an <see cref="Data.ValueObjects.AnalyticsParameterVO"/> carries. Each SDK maps the four
    /// scalar kinds its own way; a Map holds named children - <c>rv { offer, show, reward }</c> - and
    /// reaches an SDK with flat parameters as one parameter per child, <c>rv_offer</c>.
    /// </summary>
    public enum AnalyticsParameterKind
    {
        String = 0,
        Long = 1,
        Double = 2,
        Bool = 3,
        Map = 4
    }
}
