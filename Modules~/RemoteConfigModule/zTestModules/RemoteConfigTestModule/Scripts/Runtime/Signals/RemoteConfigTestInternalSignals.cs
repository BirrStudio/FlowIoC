#if UNITY_EDITOR

using FlowIoC.BaseModule.Signals;

namespace Modules.RemoteConfigModule.RemoteConfigTestModule.Signals
{
    /// <summary>What the test view and the test context say to the test's own commands.</summary>
    public class RemoteConfigTestInternalSignals : ISignalHolder
    {
        public Signal FetchNow = new();
        public Signal ReportState = new();
        public Signal<string> StateChanged = new();
    }
}

#endif
