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
            /// Takes the banner off screen and keeps it loaded - a screen's close sequence:
            /// <c>.ToSequence&lt;IAdsService.Commands.HideBanner&gt;()</c>.
            /// </summary>
            [DebugOption("Ads", "Hide banner")]
            public class HideBanner : Command
            {
                [Inject] private IAdsService _ads { get; set; }

                public override void Execute() => _ads.HideBanner();
            }
        }
    }
}
