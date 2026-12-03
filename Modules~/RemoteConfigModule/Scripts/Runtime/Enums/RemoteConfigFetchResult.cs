namespace Modules.RemoteConfigModule.Enums
{
    /// <summary>How the last fetch ended.</summary>
    public enum RemoteConfigFetchResult
    {
        /// <summary>No fetch has completed yet.</summary>
        None = 0,

        /// <summary>Fetched and activated; the values are the server's.</summary>
        Succeeded = 1,

        /// <summary>The fetch failed or timed out; the values held before stay.</summary>
        Failed = 2,

        /// <summary>The backend refused the fetch for being too frequent; the values held before stay.</summary>
        Throttled = 3,

        /// <summary>No plug is listed, so there was nothing to fetch from.</summary>
        NoProvider = 4
    }
}
