using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AdsModule.Models;

namespace Modules.AdsModule.Controllers
{
    /// <summary>The banner's master switch for this session, over CD_Ads.BannerEnabled. Not persisted.</summary>
    internal class SetBannerEnabledCommand : Command
    {
        [Inject] private IAdsModel _model { get; set; }

        [SignalParam] private bool _enabled { get; set; }

        public override void Execute()
        {
            _model.SetBannerEnabled(_enabled);
            FlowLogger.Log($"Banner enabled - {_enabled}");
        }
    }
}
