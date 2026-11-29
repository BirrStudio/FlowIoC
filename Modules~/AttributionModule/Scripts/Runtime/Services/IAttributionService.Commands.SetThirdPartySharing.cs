using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;

namespace Modules.AttributionModule.Services
{
    public partial interface IAttributionService
    {
        public static partial class Commands
        {
            /// <summary>
            /// Hands the US "do not sell or share" choice on - false stops sharing - given where the step
            /// is bound or by the step before it: <c>.ToSequence&lt;IAttributionService.Commands.SetThirdPartySharing&gt;(false)</c>.
            /// </summary>
            public class SetThirdPartySharing : Command<bool>
            {
                [Inject] private IAttributionService _attribution { get; set; }

                public override void Execute(bool enabled) => _attribution.SetThirdPartySharing(enabled);
            }
        }
    }
}
