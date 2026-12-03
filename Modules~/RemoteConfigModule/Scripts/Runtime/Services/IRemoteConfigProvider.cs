using System;
using System.Collections.Generic;
using Modules.RemoteConfigModule.Enums;

namespace Modules.RemoteConfigModule.Services
{
    /// <summary>
    /// The socket a backend's plug fills. The module calls it on the main thread and expects
    /// every callback there too, each exactly once.
    /// </summary>
    public interface IRemoteConfigProvider
    {
        string Name { get; }

        /// <summary>Brings the SDK up and loads the values activated on an earlier launch.</summary>
        void Initialize(Action<bool> ready);

        /// <summary>The activated values the backend set - never a default the SDK holds on its own.</summary>
        IReadOnlyDictionary<string, string> ActiveValues { get; }

        /// <summary>Fetches, then activates what came back, and answers how it went.</summary>
        void FetchAndActivate(TimeSpan minimumInterval, TimeSpan timeout, Action<RemoteConfigFetchResult> done);
    }
}
