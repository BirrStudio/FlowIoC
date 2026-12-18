using System.Collections.Generic;
using Modules.AnalyticsModule.BirrAnalyticsModule.Data.ValueObjects;
using Modules.AnalyticsModule.BirrAnalyticsModule.Enums;
using Modules.AnalyticsModule.Data.ValueObjects;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>
    /// The contract's events, schema 2, built ready to log: a game Command keeps one instance and
    /// calls <c>_analytics.Log(_events.LevelEnd(...))</c>, so every plug receives the same event and
    /// no name or required field is spelled by hand. Core events are for every game; LevelStart and
    /// LevelEnd are the <c>level</c> profile's; Track builds a custom <c>c_</c> event.
    /// </summary>
    public class BirrEvents
    {
        public AnalyticsEventVO FtueStep(long step, string name) =>
            new AnalyticsEventVO(BirrEventRules.FTUE_STEP).With("step", step).With("name", name);

        /// <summary>A full-screen ad (Inter, Rv) opening also sends the queue at once.</summary>
        public AnalyticsEventVO AdShow(BirrAdFormat format, string placement) =>
            new AnalyticsEventVO(BirrEventRules.AD_SHOW).With("format", Format(format)).With("placement", placement);

        /// <summary><paramref name="rewarded"/> counts an rv's reward in the session summary; the server keeps format and placement.</summary>
        public AnalyticsEventVO AdClose(BirrAdFormat format, string placement, bool rewarded = false) =>
            new AnalyticsEventVO(BirrEventRules.AD_CLOSE).With("format", Format(format)).With("placement", placement).With("rewarded", rewarded);

        /// <summary>From the mediation's paid callback - MAX's OnAdRevenuePaidEvent - in US dollars.</summary>
        public AnalyticsEventVO AdRevenue(BirrAdFormat format, string network, string placement, double revenueUsd) =>
            new AnalyticsEventVO(BirrEventRules.AD_REVENUE).With("format", Format(format)).With("network", network)
                .With("placement", placement).With("revenue_usd", revenueUsd);

        public AnalyticsEventVO RvOffer(string placement, bool accepted) =>
            new AnalyticsEventVO(BirrEventRules.RV_OFFER).With("placement", placement).With("accepted", accepted ? 1L : 0L);

        /// <summary>A store-confirmed purchase; <paramref name="currency"/> is ISO 4217, three upper-case letters.</summary>
        public AnalyticsEventVO Iap(string product, double price, string currency) =>
            new AnalyticsEventVO(BirrEventRules.IAP).With("product", product).With("price", price)
                .With("currency", (currency ?? string.Empty).ToUpperInvariant());

        public AnalyticsEventVO Screen(string name) => new AnalyticsEventVO(BirrEventRules.SCREEN).With("name", name);

        /// <summary>The level profile. Without <paramref name="sessionIndex"/> the plug fills in which level of this session it is.</summary>
        public AnalyticsEventVO LevelStart(long level, long attempt = -1, long sessionIndex = -1)
        {
            var analyticsEvent = new AnalyticsEventVO(BirrEventRules.LEVEL_START).With("level", level);

            if (attempt >= 0)
                analyticsEvent.With("attempt", attempt);

            if (sessionIndex >= 0)
                analyticsEvent.With("session_index", sessionIndex);

            return analyticsEvent;
        }

        public AnalyticsEventVO LevelEnd(BirrLevelEndVO end)
        {
            var analyticsEvent = new AnalyticsEventVO(BirrEventRules.LEVEL_END).With("level", end.Level).With("result", Result(end.Result));
            Optional(analyticsEvent, "attempt", end.Attempt);
            Optional(analyticsEvent, "retries", end.Retries);
            Optional(analyticsEvent, "duration_s", end.DurationSeconds);
            Optional(analyticsEvent, "moves", end.Moves);
            Optional(analyticsEvent, "progress", end.Progress);

            if (end.Boosters != null)
                analyticsEvent.With("boosters", end.Boosters);

            if (end.RvOffer >= 0 || end.RvShow >= 0 || end.RvReward >= 0)
                analyticsEvent.With("rv", new[]
                {
                    new AnalyticsParameterVO("offer", end.RvOffer < 0 ? 0 : end.RvOffer),
                    new AnalyticsParameterVO("show", end.RvShow < 0 ? 0 : end.RvShow),
                    new AnalyticsParameterVO("reward", end.RvReward < 0 ? 0 : end.RvReward)
                });

            Optional(analyticsEvent, "coins_earned", end.CoinsEarned);
            Optional(analyticsEvent, "coins_spent", end.CoinsSpent);
            return analyticsEvent;
        }

        /// <summary>
        /// A custom event: <c>c_</c> + a-z, 0-9 and '_', 40 characters at most, and up to 16 flat fields
        /// - a string (64 characters kept), a whole number, a decimal or a bool. Any other value is
        /// sent as its text. An event that breaks the rules is not sent to Birr Projects, and says why.
        /// </summary>
        public AnalyticsEventVO Track(string name, params (string Name, object Value)[] fields)
        {
            var analyticsEvent = new AnalyticsEventVO(name);

            foreach ((string fieldName, object value) in fields)
            {
                switch (value)
                {
                    case bool flag: analyticsEvent.With(fieldName, flag); break;
                    case int number: analyticsEvent.With(fieldName, (long) number); break;
                    case long number: analyticsEvent.With(fieldName, number); break;
                    case float number: analyticsEvent.With(fieldName, (double) number); break;
                    case double number: analyticsEvent.With(fieldName, number); break;
                    default: analyticsEvent.With(fieldName, value?.ToString() ?? string.Empty); break;
                }
            }

            return analyticsEvent;
        }

        private void Optional(AnalyticsEventVO analyticsEvent, string name, long value)
        {
            if (value >= 0)
                analyticsEvent.With(name, value);
        }

        private string Format(BirrAdFormat format) => format switch
        {
            BirrAdFormat.Rv => "rv",
            BirrAdFormat.Banner => "banner",
            _ => "inter"
        };

        private string Result(BirrLevelResult result) => result switch
        {
            BirrLevelResult.Fail => "fail",
            BirrLevelResult.Quit => "quit",
            _ => "complete"
        };
    }
}
