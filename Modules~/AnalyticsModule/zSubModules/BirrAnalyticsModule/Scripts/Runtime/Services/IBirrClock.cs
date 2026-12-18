namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>The time the plug stamps and measures with, in Unix milliseconds, UTC. A test sets it by hand.</summary>
    public interface IBirrClock
    {
        long NowMs { get; }
    }
}
