using System;
using Modules.AnalyticsModule.BirrAnalyticsModule.Data.ValueObjects;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>One POST of a JSON body; answers once, on the main thread. A test answers by hand.</summary>
    public interface IBirrTransport
    {
        void Post(string url, string json, Action<BirrPostResultVO> done);
    }
}
