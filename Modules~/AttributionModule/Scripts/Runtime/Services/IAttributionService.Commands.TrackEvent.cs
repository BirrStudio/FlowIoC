using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;

namespace Modules.AttributionModule.Services
{
    public partial interface IAttributionService
    {
        public static partial class Commands
        {
            /// <summary>
            /// Sends the event named where the step is bound, or handed on by the step before it with
            /// Release(name): <c>.ToSequence&lt;IAttributionService.Commands.TrackEvent&gt;("0010_reach_level")</c>.
            /// </summary>
            public class TrackEvent : Command<string>
            {
                [Inject] private IAttributionService _attribution { get; set; }

                public override void Execute(string name) => _attribution.TrackEvent(name);
            }
        }
    }
}
