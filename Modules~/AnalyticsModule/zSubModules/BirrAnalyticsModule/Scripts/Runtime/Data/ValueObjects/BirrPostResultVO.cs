namespace Modules.AnalyticsModule.BirrAnalyticsModule.Data.ValueObjects
{
    /// <summary>How one POST ended: the HTTP status, 0 when the network gave none, and the body.</summary>
    public readonly struct BirrPostResultVO
    {
        public readonly int Status;
        public readonly string Body;

        public BirrPostResultVO(int status, string body)
        {
            Status = status;
            Body = body ?? string.Empty;
        }

        public bool Succeeded => Status >= 200 && Status < 300;
    }
}
