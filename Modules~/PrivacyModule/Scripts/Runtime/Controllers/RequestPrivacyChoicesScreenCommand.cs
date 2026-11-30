using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.PrivacyModule.Models;
using Modules.PrivacyModule.Signals;

namespace Modules.PrivacyModule.Controllers
{
    /// <summary>Asks for Your Privacy Choices with the saved choice, which the screen shows from its first frame.</summary>
    internal class RequestPrivacyChoicesScreenCommand : Command
    {
        [Inject] private IPrivacyModel _model { get; set; }
        [InjectSignal] private PrivacySignals _signals { get; set; }

        public override void Execute() => _signals.Outgoing.PrivacyChoicesScreenRequested.Dispatch(_model.DoNotSell);
    }
}
