using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.PrivacyModule.Models;
using Modules.PrivacyModule.Signals;

namespace Modules.PrivacyModule.Controllers
{
    /// <summary>At launch, ahead of every SDK: the saved do-not-sell choice goes out, so the ad and attribution SDKs start with it.</summary>
    internal class AnnounceDoNotSellCommand : Command
    {
        [Inject] private IPrivacyModel _model { get; set; }
        [InjectSignal] private PrivacySignals _signals { get; set; }

        public override void Execute()
        {
            FlowLogger.Log($"Execute - AnnounceDoNotSellCommand | do not sell {_model.DoNotSell}");
            _signals.Outgoing.DoNotSellChanged.Dispatch(_model.DoNotSell);
        }
    }
}
