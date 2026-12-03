using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.RemoteConfigModule.Data.ValueObjects
{
    /// <summary>The module's settings, held in CD_RemoteConfig.</summary>
    [Serializable]
    public class RemoteConfigSettingsCVO
    {
        [Tooltip("The shortest time between two fetches that reach the backend, in seconds. A fetch inside it answers from the cache. Firebase's own default is 12 hours.")]
        public int MinimumFetchIntervalSeconds = 43200;

        [Tooltip("In the Editor and in a Development Build every fetch reaches the backend, so a value changed in the console shows on the next launch.")]
        public bool NoIntervalInDevelopment = true;

        [Tooltip("How long a fetch may take before it fails, in seconds. WaitUntilFetched waits no longer than this either.")]
        public float FetchTimeoutSeconds = 10f;

        [Tooltip("Values answered in the Editor only, on top of what the provider holds. A build never reads them.")]
        public List<RemoteConfigEntryCVO> EditorValues = new();

        /// <summary>The interval a launch fetch asks for in this build.</summary>
        public TimeSpan MinimumFetchInterval
        {
            get
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                if (NoIntervalInDevelopment)
                    return TimeSpan.Zero;
#endif
                return TimeSpan.FromSeconds(Mathf.Max(0, MinimumFetchIntervalSeconds));
            }
        }

        public TimeSpan FetchTimeout => TimeSpan.FromSeconds(Mathf.Max(0f, FetchTimeoutSeconds));
    }
}
