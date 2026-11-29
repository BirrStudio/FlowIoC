#if UNITY_EDITOR || DEVELOPMENT_BUILD

using System;
using FlowIoC.ConsoleModule;
using Modules.AttributionModule.Data.ValueObjects;
using Modules.AttributionModule.Services;

namespace Modules.AttributionModule.MockAttributionModule.Services
{
    /// <summary>
    /// A stand-in attribution SDK. It sends nothing: it starts at once and logs every call, so the
    /// order the module keeps - privacy before the start, the queue after it, nothing once the
    /// device is forgotten - reads in the Flow Console. Compiled only in the Editor and in a
    /// Development Build, so a release build has no plug at all.
    /// </summary>
    public class MockAttributionProvider : IAttributionProvider
    {
        public string Name => "Mock";

        public void Initialize(Action<bool> ready)
        {
            FlowLogger.Log("Initialize - mock attribution started");
            ready(true);
        }

        public void TrackEvent(string name) => FlowLogger.Log($"TrackEvent - mock {name}");

        public void TrackAdRevenue(AttributionAdRevenueVO revenue) => FlowLogger.Log($"TrackAdRevenue - mock {revenue}");

        public void SetThirdPartySharing(bool enabled) => FlowLogger.Log($"SetThirdPartySharing - mock {(enabled ? "on" : "off")}");

        public void SetGoogleDma(GoogleDmaVO dma) => FlowLogger.Log($"SetGoogleDma - mock {dma}");

        public void ForgetDevice() => FlowLogger.Log("ForgetDevice - mock forgot this device");
    }
}

#endif
