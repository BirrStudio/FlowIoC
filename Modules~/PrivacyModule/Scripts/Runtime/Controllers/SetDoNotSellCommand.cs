using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.PrivacyModule.Models;
using Modules.PrivacyModule.Signals;

namespace Modules.PrivacyModule.Controllers
{
    /// <summary>The US player changed the do-not-sell choice: it is kept, and handed on to the SDKs at once.</summary>
    internal class SetDoNotSellCommand : Command
    {
        [Inject] private IPrivacyModel _model { get; set; }
        [InjectSignal] private PrivacySignals _signals { get; set; }

        [SignalParam] private bool _doNotSell { get; set; }

        public override void Execute()
        {
            FlowLogger.Log($"Execute - SetDoNotSellCommand | do not sell {_doNotSell}");
            _model.SetDoNotSell(_doNotSell);
            _signals.Outgoing.DoNotSellChanged.Dispatch(_doNotSell);
        }
    }
}
