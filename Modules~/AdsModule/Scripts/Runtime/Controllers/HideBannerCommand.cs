using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AdsModule.Models;

namespace Modules.AdsModule.Controllers
{
    /// <summary>The game no longer wants the banner up. It stays loaded; ApplyBannerCommand takes it off screen.</summary>
    internal class HideBannerCommand : Command
    {
        [Inject] private IAdsModel _model { get; set; }

        public override void Execute()
        {
            _model.SetBannerWanted(false, null);
            FlowLogger.Log("Banner not wanted");
        }
    }
}
