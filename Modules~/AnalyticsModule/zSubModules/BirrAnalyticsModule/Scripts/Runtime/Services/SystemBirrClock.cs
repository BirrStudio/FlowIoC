using System;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>The device's wall clock.</summary>
    public class SystemBirrClock : IBirrClock
    {
        public long NowMs => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }
}
