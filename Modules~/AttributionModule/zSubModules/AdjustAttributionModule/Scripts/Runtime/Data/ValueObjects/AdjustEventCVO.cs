using System;
using UnityEngine;

namespace Modules.AttributionModule.AdjustAttributionModule.Data.ValueObjects
{
    /// <summary>One row of the event table: the game's event name and the token Adjust's dashboard gave it.</summary>
    [Serializable]
    public class AdjustEventCVO
    {
        [Tooltip("The name the game tracks - IAttributionService.TrackEvent(\"0010_reach_level\").")]
        public string Name = string.Empty;

        [Tooltip("The event token from Adjust's dashboard. Empty: the event is logged and not sent.")]
        public string Token = string.Empty;
    }
}
