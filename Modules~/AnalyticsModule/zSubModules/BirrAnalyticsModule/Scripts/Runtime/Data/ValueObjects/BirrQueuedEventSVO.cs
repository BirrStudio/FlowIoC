using System;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Data.ValueObjects
{
    /// <summary>
    /// One event waiting on the device. Its Id goes out unchanged on every resend, so the server
    /// counts it once; Aggregate is the mode it was captured in, and a batch never mixes the two.
    /// P is the event's parameters already written as a JSON object.
    /// </summary>
    [Serializable]
    public class BirrQueuedEventSVO
    {
        public string Id;
        public long T;
        public string Name;
        public long Session;
        public int DayFirst;
        public bool Aggregate;
        public string P;
    }
}
