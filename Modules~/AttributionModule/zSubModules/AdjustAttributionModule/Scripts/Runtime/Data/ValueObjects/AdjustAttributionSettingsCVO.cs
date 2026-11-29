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
    }
}
