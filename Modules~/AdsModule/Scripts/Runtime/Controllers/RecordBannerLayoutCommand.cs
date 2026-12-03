using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.AdsModule.Models;
using UnityEngine;

namespace Modules.AdsModule.Controllers
{
    /// <summary>The provider says where the banner sits, in screen pixels; ApplyBannerCommand announces it.</summary>
    internal class RecordBannerLayoutCommand : Command
    {
        [Inject] private IAdsModel _model { get; set; }

        [SignalParam] private Rect _rect { get; set; }

        public override void Execute() => _model.SetBannerRect(_rect);
    }
}
