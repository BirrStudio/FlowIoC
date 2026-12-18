using System.Collections.Generic;
using Modules.AnalyticsModule.BirrAnalyticsModule.Data.ValueObjects;
using Modules.AnalyticsModule.BirrAnalyticsModule.Enums;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>
    /// The contract's consent table. The game's Google consent answer (analytics_storage) decides
    /// when there is one; then the TCF keys - gdprApplies 0 is outside GDPR, otherwise purposes 1
    /// (storage) and 7-9 (measurement) must all be given. With no signal at all the device's region
    /// and time zone decide: inside the EU/EEA/UK, or unsure, is Aggregate; outside is Normal.
    /// </summary>
    public class BirrConsentResolver
    {
        private readonly int[] _measurementPurposes = {1, 7, 8, 9};

        // GDPR reaches the EEA - the EU and Iceland, Liechtenstein, Norway - and the UK keeps its own copy.
        private readonly HashSet<string> _regions = new()
        {
            "AT", "BE", "BG", "HR", "CY", "CZ", "DK", "EE", "FI", "FR", "DE", "GR", "HU", "IE", "IT", "LV", "LT",
            "LU", "MT", "NL", "PL", "PT", "RO", "SK", "SI", "ES", "SE", "IS", "LI", "NO", "GB"
        };

        private readonly HashSet<string> _timeZones = new()
        {
            "Europe/Amsterdam", "Europe/Athens", "Europe/Berlin", "Europe/Bratislava", "Europe/Brussels",
            "Europe/Bucharest", "Europe/Budapest", "Europe/Busingen", "Europe/Copenhagen", "Europe/Dublin",
            "Europe/Helsinki", "Europe/Lisbon", "Europe/Ljubljana", "Europe/Luxembourg", "Europe/Madrid",
            "Europe/Malta", "Europe/Mariehamn", "Europe/Oslo", "Europe/Paris", "Europe/Prague", "Europe/Riga",
            "Europe/Rome", "Europe/Sofia", "Europe/Stockholm", "Europe/Tallinn", "Europe/Vaduz", "Europe/Vienna",
            "Europe/Vilnius", "Europe/Warsaw", "Europe/Zagreb", "Europe/Nicosia", "Asia/Nicosia", "Asia/Famagusta",
            "Atlantic/Reykjavik", "Atlantic/Canary", "Atlantic/Madeira", "Atlantic/Azores", "Africa/Ceuta",
            "Arctic/Longyearbyen", "Europe/London", "Europe/Belfast", "Europe/Guernsey", "Europe/Isle_of_Man",
            "Europe/Jersey", "Europe/Gibraltar"
        };

        public BirrAnalyticsMode Resolve(bool? googleAnalyticsStorage, BirrTcfVO tcf, string region, string timeZone)
        {
            if (googleAnalyticsStorage.HasValue)
                return googleAnalyticsStorage.Value ? BirrAnalyticsMode.Normal : BirrAnalyticsMode.Aggregate;

            if (tcf.GdprApplies == 0)
                return BirrAnalyticsMode.Normal;

            if (tcf.GdprApplies == 1 || tcf.PurposeConsents.Length > 0)
                return HasMeasurementConsent(tcf.PurposeConsents) ? BirrAnalyticsMode.Normal : BirrAnalyticsMode.Aggregate;

            return IsOutsideGdpr(region, timeZone) ? BirrAnalyticsMode.Normal : BirrAnalyticsMode.Aggregate;
        }

        private bool HasMeasurementConsent(string purposes)
        {
            foreach (int purpose in _measurementPurposes)
                if (purposes.Length < purpose || purposes[purpose - 1] != '1')
                    return false;

            return true;
        }

        /// <summary>Outside only when something known says outside and nothing says inside; both unknown is unsure, so inside.</summary>
        private bool IsOutsideGdpr(string region, string timeZone)
        {
            bool regionKnown = !string.IsNullOrEmpty(region) && region.Length == 2;
            bool zoneKnown = !string.IsNullOrEmpty(timeZone) && timeZone.Contains("/");

            if (regionKnown && _regions.Contains(region.ToUpperInvariant()))
                return false;

            if (zoneKnown && _timeZones.Contains(timeZone))
                return false;

            return regionKnown || zoneKnown;
        }
    }
}
