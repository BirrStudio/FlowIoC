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
            /// The banner's master switch for this session, over CD_Ads.BannerEnabled - what a
            /// remote config flag sets: <c>.ToSequence&lt;IAdsService.Commands.SetBannerEnabled&gt;(false)</c>.
            /// Off hides a banner that is up; on shows it again if it is still wanted.
            /// </summary>
            [DebugOption("Ads", "Banner on", Argument = true)]
            [DebugOption("Ads", "Banner off", Argument = false)]
            public class SetBannerEnabled : Command<bool>
            {
                [Inject] private IAdsService _ads { get; set; }

                public override void Execute(bool enabled) => _ads.SetBannerEnabled(enabled);
            }
        }
    }
}
