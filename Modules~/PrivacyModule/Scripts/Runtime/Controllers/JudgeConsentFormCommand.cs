using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.ConsentModule.Shared.Data.ValueObjects;
using Modules.PrivacyModule.Models;

namespace Modules.PrivacyModule.Controllers
{
    /// <summary>
    /// The consent form is asked for again only when the answer has no consent where one is
    /// required - after Delete my data reset it in the same process, where a consent provider that
    /// already ran its flow does not run it again - and only once a session, so a form that fails or is closed unanswered
    /// does not reopen in a loop. Any other answer stops the sequence here.
    /// </summary>
    internal class JudgeConsentFormCommand : Command
    {
        [Inject] private IPrivacyModel _model { get; set; }

        [SignalParam] private ConsentVO _consent { get; set; }

        public override void Execute()
        {
            if (_model.TakeConsentFormRequest(_consent))
            {
                FlowLogger.Log("Execute - JudgeConsentFormCommand | no consent where one is required, the form opens");
                return;
            }

            Retain();
            Stop();
        }
    }
}
