using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;

namespace Modules.PublishingConnectorModule.Controllers
{
    /// <summary>
    /// Privacy's do-not-sell choice as Adjust's third-party sharing, for
    /// IAttributionService.Commands.SetThirdPartySharing behind it: opting out turns sharing off.
    /// </summary>
    public class ToThirdPartySharingCommand : Command
    {
        [SignalParam] private bool _doNotSell { get; set; }

        public override void Execute()
        {
            Retain();
            Release(!_doNotSell);
        }
    }
}
