using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.PrivacyModule.Models;

namespace Modules.PrivacyModule.Controllers
{
    /// <summary>
    /// At launch: a deletion left unfinished - the app was killed between its first and its last
    /// step - goes on from here; otherwise the sequence stops and the boot goes on as usual.
    /// </summary>
    internal class JudgeDeletePendingCommand : Command
    {
        [Inject] private IPrivacyModel _model { get; set; }

        public override void Execute()
        {
            if (_model.IsDeletePending)
            {
                FlowLogger.LogWarning("Execute - JudgeDeletePendingCommand | a deletion was left unfinished; it is finished now");
                return;
            }

            Retain();
            Stop();
        }
    }
}
