using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AdsModule.Models;

namespace Modules.AdsModule.Controllers
{
    /// <summary>The game wants the banner up for this placement; ApplyBannerCommand decides whether it shows.</summary>
    internal class ShowBannerCommand : Command
    {
        [Inject] private IAdsModel _model { get; set; }

        [SignalParam] private string _placement { get; set; }

        public override void Execute()
        {
            _model.SetBannerWanted(true, _placement ?? string.Empty);
            FlowLogger.Log($"Banner wanted - {_model.BannerPlacement}");
        }
    }
}
