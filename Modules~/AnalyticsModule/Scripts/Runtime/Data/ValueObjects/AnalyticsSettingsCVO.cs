using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.AnalyticsModule.Data.ValueObjects
{
    /// <summary>The knobs CD_Analytics carries. The defaults are what a game gets without touching the asset.</summary>
    [Serializable]
    public class AnalyticsSettingsCVO
    {
        [Tooltip("Hand no provider an event, a user id or a user property until the first SetConsent; then the consent goes first and the rest follows in order. For a game whose consent form answers after boot, so no SDK collects before the player has answered.")]
        public bool HoldUntilConsent;

        [Tooltip("Which events each provider receives. With no rule every event goes to every provider. An Exclude rule keeps a matching event from its provider; a provider with IncludeOnly rules receives only the events matching one of them. Exclude wins.")]
        public List<AnalyticsFilterCVO> Filters = new();
    }
}
