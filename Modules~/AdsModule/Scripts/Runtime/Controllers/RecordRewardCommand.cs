using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AdsModule.Data.ValueObjects;
using Modules.AdsModule.Models;
using Modules.AdsModule.Shared.Enums;

namespace Modules.AdsModule.Controllers
{
    /// <summary>The reward was earned. The show is not over yet - Closed ends it - so only the fact is kept.</summary>
    internal class RecordRewardCommand : Command
    {
        [Inject] private IAdsModel _model { get; set; }

        [SignalParam] private AdRewardVO _reward { get; set; }

        public override void Execute()
        {
            ShowVO current = _model.Current;

            // A network may report the reward after the close: that show is already answered, and an
            // interstitial opened since has earned nothing.
            if (current == null || current.Format != AdFormat.Rewarded)
            {
                FlowLogger.Log($"Reward earned - {_reward} with no rewarded show in progress; ignored.");
                return;
            }

            current.Rewarded = true;
            current.Reward = _reward;
            FlowLogger.Log($"Reward earned - {_reward} ({current})");
        }
    }
}
