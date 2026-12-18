using System;
using System.Collections.Generic;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Data.ValueObjects
{
    /// <summary>The offline queue as it is written to the device, oldest first.</summary>
    [Serializable]
    public class BirrQueueSVO
    {
        public List<BirrQueuedEventSVO> Events = new();
    }
}
