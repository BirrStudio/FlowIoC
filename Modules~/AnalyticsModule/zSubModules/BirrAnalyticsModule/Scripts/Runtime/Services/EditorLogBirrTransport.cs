using System;
using FlowIoC.ConsoleModule;
using Modules.AnalyticsModule.BirrAnalyticsModule.Data.ValueObjects;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>
    /// What the Editor posts with unless SendFromEditor is ticked: the batch is logged and taken as
    /// accepted, so a test session in the Editor never reaches the game's numbers.
    /// </summary>
    public class EditorLogBirrTransport : IBirrTransport
    {
        public void Post(string url, string json, Action<BirrPostResultVO> done)
        {
            FlowLogger.Log($"Post - not sent from the Editor (SendFromEditor is off): {json}");
            done(new BirrPostResultVO(200, string.Empty));
        }
    }
}
