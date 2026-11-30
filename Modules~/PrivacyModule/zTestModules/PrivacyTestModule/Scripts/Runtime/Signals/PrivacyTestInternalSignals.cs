#if UNITY_EDITOR
using FlowIoC.BaseModule.Signals;

namespace Modules.PrivacyModule.PrivacyTestModule.Signals
{
    internal class PrivacyTestInternalSignals : ISignalHolder
    {
        /// <summary>The scene is up: the controls screen opens.</summary>
        public Signal OpenControls = new();
    }
}
#endif
