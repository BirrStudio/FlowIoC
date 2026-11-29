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
            /// Starts the SDK where the game's flow wants it - after consent. Only needed when
            /// CD_Attribution.InitializeOnLaunch is off: <c>.ToSequence&lt;IAttributionService.Commands.Initialize&gt;()</c>.
            /// </summary>
            [DebugOption("Attribution", "Initialize")]
            public class Initialize : Command
            {
                [Inject] private IAttributionService _attribution { get; set; }

                public override void Execute() => _attribution.Initialize();
            }
        }
    }
}
