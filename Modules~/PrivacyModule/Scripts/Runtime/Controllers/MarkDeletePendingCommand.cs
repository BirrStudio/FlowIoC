using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.PrivacyModule.Models;

namespace Modules.PrivacyModule.Controllers
{
    /// <summary>
    /// The first step of a deletion: the flag that says one is under way reaches the disk before
    /// anything is deleted, so a kill half way leaves the next launch something to finish.
    /// </summary>
    internal class MarkDeletePendingCommand : Command
    {
        [Inject] private IPrivacyModel _model { get; set; }

        public override void Execute()
        {
            FlowLogger.Log("Execute - MarkDeletePendingCommand");
            _model.MarkDeletePending();
        }
    }
}
