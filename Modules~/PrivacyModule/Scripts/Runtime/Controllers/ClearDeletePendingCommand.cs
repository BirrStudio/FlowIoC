using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.PrivacyModule.Models;

namespace Modules.PrivacyModule.Controllers
{
    /// <summary>
    /// The deletion is done: the flag goes. ClearPlayerPrefsCommand before it has already taken it
    /// with every other key; this step says so in the flow, and clears it on its own if a later
    /// change ever stops clearing every key.
    /// </summary>
    internal class ClearDeletePendingCommand : Command
    {
        [Inject] private IPrivacyModel _model { get; set; }

        public override void Execute()
        {
            FlowLogger.Log("Execute - ClearDeletePendingCommand");
            _model.ClearDeletePending();
        }
    }
}
