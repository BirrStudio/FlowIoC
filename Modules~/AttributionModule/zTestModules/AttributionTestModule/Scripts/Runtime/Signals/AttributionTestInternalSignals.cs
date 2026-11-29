#if UNITY_EDITOR

using FlowIoC.BaseModule.Signals;

namespace Modules.AttributionModule.AttributionTestModule.Signals
{
    /// <summary>The test scene's buttons in, and the state text out.</summary>
    public class AttributionTestInternalSignals : ISignalHolder
    {
        public Signal TrackEvent = new();
        public Signal TrackAdRevenue = new();
        public Signal SharingOff = new();
        public Signal GoogleDma = new();
        public Signal Initialize = new();
        public Signal ForgetDevice = new();
        public Signal ReportState = new();
        public Signal<string> StateChanged = new();
    }
}

#endif
