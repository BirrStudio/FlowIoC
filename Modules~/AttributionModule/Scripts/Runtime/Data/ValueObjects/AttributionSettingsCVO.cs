using System;
using UnityEngine;

namespace Modules.AttributionModule.Data.ValueObjects
{
    /// <summary>The knobs CD_Attribution carries. The defaults are what a game gets without touching the asset.</summary>
    [Serializable]
    public class AttributionSettingsCVO
    {
        [Tooltip("Start the plugged SDK when the Root launches. Off: the game binds IAttributionService.Commands.Initialize after its consent step.")]
        public bool InitializeOnLaunch = true;

        [Tooltip("Send ad revenue. Off: TrackAdRevenue is logged and skipped.")]
        public bool TrackAdRevenue = true;
    }
}
