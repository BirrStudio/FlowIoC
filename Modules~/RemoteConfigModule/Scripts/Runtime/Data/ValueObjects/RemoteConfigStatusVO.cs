using System;
using Modules.RemoteConfigModule.Enums;

namespace Modules.RemoteConfigModule.Data.ValueObjects
{
    /// <summary>When the last fetch completed, and how. The time is null until a fetch reached the backend.</summary>
    public readonly struct RemoteConfigStatusVO
    {
        public readonly DateTime? LastFetchTimeUtc;
        public readonly RemoteConfigFetchResult LastResult;

        public RemoteConfigStatusVO(DateTime? lastFetchTimeUtc, RemoteConfigFetchResult lastResult)
        {
            LastFetchTimeUtc = lastFetchTimeUtc;
            LastResult = lastResult;
        }

        public override string ToString() =>
            LastFetchTimeUtc.HasValue ? $"{LastResult} at {LastFetchTimeUtc.Value:HH:mm:ss} UTC" : LastResult.ToString();
    }
}
