using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;

namespace FlowIoC.ScreenModule.Service
{
    public partial interface IScreenService
    {
        public static partial class Commands
        {
            /// <summary>
            /// Takes every screen off the stage and closes none: they stay open, run on and come back
            /// with ShowStage. Hide all, beside it on the panel, closes them for good.
            /// </summary>
            [DebugOption("Screen", "Hide the stage")]
            public class HideStage : Command
            {
                [Inject] private IScreenService _screenService { get; set; }

                public override void Execute() => _screenService.Stage.Hide();
            }
        }
    }
}
