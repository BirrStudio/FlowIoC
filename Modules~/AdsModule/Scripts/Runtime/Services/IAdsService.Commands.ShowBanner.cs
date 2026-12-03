using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;

namespace Modules.AdsModule.Services
{
    public partial interface IAdsService
    {
        public static partial class Commands
        {
            /// <summary>
            /// Wants the banner up for the placement given where the step is bound - a screen's
            /// open sequence: <c>.ToSequence&lt;IAdsService.Commands.ShowBanner&gt;("gameplay")</c>.
            /// It does not wait for the banner to load; the game follows Outgoing.BannerChanged.
            /// </summary>
            [DebugOption("Ads", "Show banner", Argument = "debug")]
            public class ShowBanner : Command<string>
            {
                [Inject] private IAdsService _ads { get; set; }

                public override void Execute(string placement) => _ads.ShowBanner(placement);
            }
        }
    }
}
