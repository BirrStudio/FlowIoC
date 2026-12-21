using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;

namespace FlowIoC.ScreenModule.Service
{
    public partial interface IScreenService
    {
        public static partial class Commands
        {
            /// <summary>Puts the screens HideStage took off the stage back, as they were.</summary>
            [DebugOption("Screen", "Show the stage")]
            public class ShowStage : Command
            {
                [Inject] private IScreenService _screenService { get; set; }

                public override void Execute() => _screenService.Stage.Show();
            }
        }
    }
}
