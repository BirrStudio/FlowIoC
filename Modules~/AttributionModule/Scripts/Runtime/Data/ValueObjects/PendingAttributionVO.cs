namespace Modules.AttributionModule.Data.ValueObjects
{
    /// <summary>One send waiting for the SDK to start: an event's name, or an ad revenue.</summary>
    public readonly struct PendingAttributionVO
    {
        public readonly string EventName;
        public readonly AttributionAdRevenueVO? Revenue;

        private PendingAttributionVO(string eventName, AttributionAdRevenueVO? revenue)
        {
            EventName = eventName;
            Revenue = revenue;
        }

        public static PendingAttributionVO Event(string name) => new(name, null);

        public static PendingAttributionVO AdRevenue(AttributionAdRevenueVO revenue) => new(null, revenue);

        public bool IsRevenue => Revenue.HasValue;
    }
}
