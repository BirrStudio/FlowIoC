using System;
using System.Collections.Generic;
using Modules.RemoteConfigModule.Data.ValueObjects;

namespace Modules.RemoteConfigModule.Services
{
    /// <summary>
    /// The values a publisher sets remotely. A key with no value answers null or false, so the
    /// caller keeps its own default: <c>_remoteConfig.TryGetLong("time_cap", out long cap) ? cap : 60</c>.
    /// The values are fetched and activated at launch; a value fetched later takes effect for
    /// whoever reads after Outgoing.Activated.
    /// </summary>
    public partial interface IRemoteConfigService
    {
        /// <summary>The value as text, or null when the key has no value.</summary>
        string GetString(string key);

        /// <summary>true/1/yes/on and false/0/no/off, as Firebase reads them; false when there is no such value.</summary>
        bool TryGetBool(string key, out bool value);

        bool TryGetLong(string key, out long value);

        /// <summary>Read in the invariant culture, so "1.5" is 1.5 on every device.</summary>
        bool TryGetDouble(string key, out double value);

        /// <summary>Every value the getters answer from.</summary>
        IReadOnlyDictionary<string, string> ActiveValues { get; }

        RemoteConfigStatusVO Status { get; }

        /// <summary>The launch fetch has completed, whatever its outcome.</summary>
        bool HasFetched { get; }

        /// <summary>How long a fetch may take; WaitUntilFetched waits no longer.</summary>
        TimeSpan FetchTimeout { get; }

        /// <summary>Fetches past the cache, activates, and answers true when it succeeded.</summary>
        void FetchNow(Action<bool> done = null);

        /// <summary>Called by a plug's hosted context in its Setup.</summary>
        void Plug(IRemoteConfigProvider provider);

        void Unplug(IRemoteConfigProvider provider);
    }
}
