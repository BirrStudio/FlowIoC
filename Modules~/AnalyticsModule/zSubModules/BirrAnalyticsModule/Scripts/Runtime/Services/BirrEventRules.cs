using System.Collections.Generic;
using System.Text.RegularExpressions;
using Modules.AnalyticsModule.Data.ValueObjects;
using Modules.AnalyticsModule.Enums;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>
    /// The contract's event table, schema 2: which names exist, which the plug writes itself,
    /// which reach the server in Aggregate mode, which detail level 2 keeps for sampled installs
    /// only, which parameters each one needs, and what a custom <c>c_</c> event may carry.
    /// </summary>
    public class BirrEventRules
    {
        public const string FIRST_OPEN = "first_open";
        public const string SESSION_START = "session_start";
        public const string SESSION_END = "session_end";
        public const string FTUE_STEP = "ftue_step";
        public const string AD_SHOW = "ad_show";
        public const string AD_CLOSE = "ad_close";
        public const string AD_REVENUE = "ad_revenue";
        public const string RV_OFFER = "rv_offer";
        public const string IAP = "iap";
        public const string SCREEN = "screen";
        public const string LEVEL_START = "level_start";
        public const string LEVEL_END = "level_end";

        // Temporary on the server: a game that already sends these to GA4 sends them here too, and
        // the server stores each as level_end result=quit with a reason (menu, restart, abandoned).
        public const string LEVEL_QUIT = "level_quit";
        public const string LEVEL_RESTART = "level_restart";
        public const string LEVEL_ABANDONED = "level_abandoned";
        public const string CUSTOM_PREFIX = "c_";

        public const int CUSTOM_NAME_LENGTH = 40;
        public const int CUSTOM_FIELD_COUNT = 16;
        public const int CUSTOM_JSON_BYTES = 1024;

        private readonly HashSet<string> _known = new()
        {
            FIRST_OPEN, SESSION_START, SESSION_END, FTUE_STEP, AD_SHOW, AD_CLOSE, AD_REVENUE, RV_OFFER, IAP, SCREEN,
            LEVEL_START, LEVEL_END, LEVEL_QUIT, LEVEL_RESTART, LEVEL_ABANDONED
        };

        private readonly HashSet<string> _written = new() {FIRST_OPEN, SESSION_START, SESSION_END};

        private readonly HashSet<string> _aggregate = new() {SESSION_END, LEVEL_END, LEVEL_QUIT, LEVEL_RESTART, LEVEL_ABANDONED, AD_REVENUE, IAP};

        private readonly HashSet<string> _sampled = new() {RV_OFFER, SCREEN};

        private readonly Dictionary<string, string[]> _required = new()
        {
            {FTUE_STEP, new[] {"step", "name"}},
            {AD_SHOW, new[] {"format"}},
            {AD_CLOSE, new[] {"format"}},
            {AD_REVENUE, new[] {"revenue_usd"}},
            {RV_OFFER, new[] {"accepted"}},
            {IAP, new[] {"product", "price", "currency"}},
            {SCREEN, new[] {"name"}},
            {LEVEL_START, new[] {"level"}},
            {LEVEL_END, new[] {"level", "result"}},
            {LEVEL_QUIT, new[] {"level"}},
            {LEVEL_RESTART, new[] {"level"}},
            {LEVEL_ABANDONED, new[] {"level"}}
        };

        private readonly Regex _customName = new("^c_[a-z0-9_]+$");
        private readonly Regex _fieldName = new("^[a-z][a-z0-9_]{0,31}$");

        public bool IsCustom(string name) => name != null && name.StartsWith(CUSTOM_PREFIX);

        public bool IsKnown(string name) => name != null && (_known.Contains(name) || IsCustom(name));

        /// <summary>Written by the plug from the app's own life; the game does not log these.</summary>
        public bool IsWrittenByPlug(string name) => _written.Contains(name);

        public bool IsSentInAggregate(string name) => _aggregate.Contains(name);

        /// <summary>At detail level 2, sent only from a sampled install.</summary>
        public bool IsSampledAtDetail2(string name) => _sampled.Contains(name);

        /// <summary>Sent at every detail level, so a day_first put on it is never lost to sampling.</summary>
        public bool CanCarryDayFirst(string name) => IsKnown(name) && !_sampled.Contains(name);

        /// <summary>The parameters the server requires on a named event that this one lacks; empty when complete.</summary>
        public List<string> MissingParameters(AnalyticsEventVO analyticsEvent)
        {
            var missing = new List<string>();

            if (!_required.TryGetValue(analyticsEvent.Name, out string[] names))
                return missing;

            foreach (string required in names)
            {
                bool found = false;

                foreach (AnalyticsParameterVO parameter in analyticsEvent.Parameters)
                    found |= parameter.Name == required;

                if (!found)
                    missing.Add(required);
            }

            return missing;
        }

        /// <summary>
        /// Why a custom event breaks the server's rules, or empty: <c>c_</c> + a-z, 0-9 and '_' in 40
        /// characters, at most 16 flat fields named <c>[a-z][a-z0-9_]{0,31}</c>. The 1 KB limit is the
        /// tracker's, on the written JSON.
        /// </summary>
        public string CustomProblem(AnalyticsEventVO analyticsEvent)
        {
            string name = analyticsEvent.Name;

            if (name.Length > CUSTOM_NAME_LENGTH || !_customName.IsMatch(name))
                return "the name must be c_ followed by a-z, 0-9 and '_', 40 characters at most";

            if (analyticsEvent.Parameters.Count > CUSTOM_FIELD_COUNT)
                return $"{analyticsEvent.Parameters.Count} fields, past {CUSTOM_FIELD_COUNT}";

            foreach (AnalyticsParameterVO parameter in analyticsEvent.Parameters)
            {
                if (parameter.Kind == AnalyticsParameterKind.Map)
                    return $"field '{parameter.Name}' is a map; a custom event's fields are flat";

                if (parameter.Name == null || !_fieldName.IsMatch(parameter.Name))
                    return $"field '{parameter.Name}' must match [a-z][a-z0-9_]{{0,31}}";
            }

            return string.Empty;
        }
    }
}
