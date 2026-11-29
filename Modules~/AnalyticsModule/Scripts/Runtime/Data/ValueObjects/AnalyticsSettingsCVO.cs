using System;
using UnityEngine;

namespace Modules.AnalyticsModule.Data.ValueObjects
{
    /// <summary>The knobs CD_Analytics carries. The defaults are what a game gets without touching the asset.</summary>
    [Serializable]
    public class AnalyticsSettingsCVO
    {
        [Tooltip("Hand no provider an event, a user id or a user property until the first SetConsent; then the consent goes first and the rest follows in order. For a game whose consent form answers after boot, so no SDK collects before the player has answered.")]
        public bool HoldUntilConsent;
    }
}
