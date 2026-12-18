using System.Collections.Generic;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>
    /// The contract's event table: which names exist, which the plug writes itself, which reach
    /// the server in Aggregate mode, and which detail level 2 keeps for sampled installs only.
    /// </summary>
    public class BirrEventRules
    {
        public const string FIRST_OPEN = "first_open";
        public const string SESSION_START = "session_start";
        public const string SESSION_END = "session_end";
        public const string LEVEL_START = "level_start";
        public const string LEVEL_END = "level_end";
        public const string RV_OFFER = "rv_offer";
        public const string RV_SHOW = "rv_show";
        public const string RV_REWARD = "rv_reward";
        public const string AD_REVENUE = "ad_revenue";
        public const string IAP = "iap";

        private readonly HashSet<string> _known = new()
        {
            FIRST_OPEN, SESSION_START, SESSION_END, LEVEL_START, LEVEL_END, RV_OFFER, RV_SHOW, RV_REWARD, AD_REVENUE, IAP
        };

        private readonly HashSet<string> _written = new() {FIRST_OPEN, SESSION_START, SESSION_END};

        private readonly HashSet<string> _aggregate = new() {SESSION_END, LEVEL_END, AD_REVENUE, IAP};

        private readonly HashSet<string> _sampled = new() {LEVEL_START, RV_OFFER, RV_SHOW, RV_REWARD};

        public bool IsKnown(string name) => name != null && _known.Contains(name);

        /// <summary>Written by the plug from the app's own life; the game does not log these.</summary>
        public bool IsWrittenByPlug(string name) => _written.Contains(name);

        public bool IsSentInAggregate(string name) => _aggregate.Contains(name);

        /// <summary>At detail level 2, sent only from a sampled install.</summary>
        public bool IsSampledAtDetail2(string name) => _sampled.Contains(name);

        /// <summary>
        /// Sent at every detail level, so a day_first put on it is never lost to sampling - the only
        /// events that carry the mark.
        /// </summary>
        public bool CanCarryDayFirst(string name) => _known.Contains(name) && !_sampled.Contains(name);
    }
}
