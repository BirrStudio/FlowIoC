using System.Collections.Generic;
using Modules.AnalyticsModule.BirrAnalyticsModule.Enums;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Data.ValueObjects
{
    /// <summary>
    /// What the level profile's level_end carries. Level and Result are required; a field left at
    /// -1 (or null) is not sent. Duration is active time; Progress, 0-100, says how far a loss got.
    /// </summary>
    public class BirrLevelEndVO
    {
        public long Level;
        public BirrLevelResult Result;
        public long Attempt = -1;
        public long Retries = -1;
        public long DurationSeconds = -1;
        public long Moves = -1;
        public long Progress = -1;
        public IReadOnlyDictionary<string, long> Boosters;
        public long RvOffer = -1;
        public long RvShow = -1;
        public long RvReward = -1;
        public long CoinsEarned = -1;
        public long CoinsSpent = -1;
    }
}
