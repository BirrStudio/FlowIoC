using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;

namespace Modules.AttributionModule.Services
{
    public partial interface IAttributionService
    {
        public static partial class Commands
        {
            /// <summary>
            /// "Delete my data": the SDK forgets this device and stops for this install, before or after
            /// it started: <c>.ToSequence&lt;IAttributionService.Commands.ForgetDevice&gt;()</c>.
            /// </summary>
            [DebugOption("Attribution", "Forget device")]
            public class ForgetDevice : Command
            {
                [Inject] private IAttributionService _attribution { get; set; }

                public override void Execute() => _attribution.ForgetDevice();
            }
        }
    }
}
