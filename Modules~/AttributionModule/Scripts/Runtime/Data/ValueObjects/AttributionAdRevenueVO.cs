using System.Globalization;

namespace Modules.AttributionModule.Data.ValueObjects
{
    /// <summary>
    /// What one ad impression paid, in the words attribution SDKs take it. The game's Connector
    /// builds it from the ad module's revenue announcement; Source names the mediation the way the
    /// SDK expects it - <c>"applovin_max_sdk"</c> for MAX with Adjust.
    /// </summary>
    public readonly struct AttributionAdRevenueVO
    {
        public readonly string Source;
        public readonly double Revenue;
        public readonly string Currency;
        public readonly string Network;
        public readonly string Unit;
        public readonly string Placement;

        public AttributionAdRevenueVO(string source, double revenue, string currency, string network, string unit,
            string placement)
        {
            Source = source ?? string.Empty;
            Revenue = revenue;
            Currency = currency ?? string.Empty;
            Network = network ?? string.Empty;
            Unit = unit ?? string.Empty;
            Placement = placement ?? string.Empty;
        }

        public override string ToString() =>
            $"{Source} {Network} {Revenue.ToString(CultureInfo.InvariantCulture)} {Currency} ({Placement})";
    }
}
