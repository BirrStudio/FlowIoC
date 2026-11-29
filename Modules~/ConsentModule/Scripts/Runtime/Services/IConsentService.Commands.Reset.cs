using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;

namespace Modules.ConsentModule.Services
{
    public partial interface IConsentService
    {
        public static partial class Commands
        {
            /// <summary>
            /// "Delete my data": the stored consent is forgotten, so the next launch asks like a first
            /// install - <c>.ToSequence&lt;IConsentService.Commands.Reset&gt;()</c>. The ATT answer is the
            /// system's and stays.
            /// </summary>
            [DebugOption("Consent", "Reset")]
            public class Reset : Command
            {
                [Inject] private IConsentService _consent { get; set; }

                public override void Execute() => _consent.Reset();
            }
        }
    }
}
