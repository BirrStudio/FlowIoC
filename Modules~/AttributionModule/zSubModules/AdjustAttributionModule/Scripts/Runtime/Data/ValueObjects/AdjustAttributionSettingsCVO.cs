using System;
using System.Collections.Generic;
using Modules.AttributionModule.AdjustAttributionModule.Enums;
using UnityEngine;

namespace Modules.AttributionModule.AdjustAttributionModule.Data.ValueObjects
{
    /// <summary>What CD_AdjustAttribution carries: the app per store, the release environment, the ATT wait and the event table.</summary>
    [Serializable]
    public class AdjustAttributionSettingsCVO
    {
        [Tooltip("The Android app's token from Adjust's dashboard.")]
        public string AndroidAppToken = string.Empty;

        [Tooltip("The iOS app's token from Adjust's dashboard.")]
        public string IosAppToken = string.Empty;

        [Tooltip("Where a release build reports. The Editor and a Development Build always use Sandbox.")]
        public AdjustReleaseEnvironment ReleaseEnvironment = AdjustReleaseEnvironment.Production;

        [Tooltip("iOS: seconds Adjust waits for the ATT answer before its first session - the prompt MAX's consent flow shows. 0: no wait.")]
        public int AttConsentWaitingIntervalSeconds;

        [Tooltip("The game's event names and their Adjust tokens. A name with no row, or with an empty token, is logged and not sent.")]
        public List<AdjustEventCVO> Events = new();

        /// <summary>The platform being built - iOS on an iOS build or build target, Android otherwise - so the Setup check and Initialize read the same token.</summary>
        public string AppTokenPlatform =>
#if UNITY_IOS
            "iOS";
#else
            "Android";
#endif

        /// <summary>The token for <see cref="AppTokenPlatform"/>.</summary>
        public string AppToken =>
#if UNITY_IOS
            IosAppToken;
#else
            AndroidAppToken;
#endif

        /// <summary>False when the token is empty or still a TODO_ placeholder.</summary>
        public bool HasAppToken => !string.IsNullOrWhiteSpace(AppToken) && !AppToken.StartsWith("TODO_");
    }
}
