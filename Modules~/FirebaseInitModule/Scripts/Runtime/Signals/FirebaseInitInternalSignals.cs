using FlowIoC.BaseModule.Signals;

namespace Modules.FirebaseInitModule.Signals
{
    internal class FirebaseInitInternalSignals : ISignalHolder
    {
        public Signal Check = new();
    }
}
