using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;

namespace Modules.PublishingConnectorModule.Controllers
{
    /// <summary>Privacy's do-not-sell choice as it is, for IAdsService.Commands.SetDoNotSell behind it.</summary>
    public class ToDoNotSellCommand : Command
    {
        [SignalParam] private bool _doNotSell { get; set; }

        public override void Execute()
        {
            Retain();
            Release(_doNotSell);
        }
    }
}
