using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AdsModule.Data.ValueObjects;
using Modules.AdsModule.Models;
using Modules.AdsModule.Shared.Enums;
using UnityEngine;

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

            // Later than the wait after a close: that show is already answered, and an interstitial
            // opened since has earned nothing. The time says how much longer the wait had to be.
            if (current == null || current.Format != AdFormat.Rewarded)
            {
                FlowLogger.Log($"Reward earned - {_reward} with no rewarded show in progress; ignored. "
                    + $"The last rewarded ad was answered {Time.realtimeSinceStartup - _model.LastRewardedTime:0.00} s ago.");
                return;
            }

            current.Rewarded = true;
            current.Reward = _reward;
            FlowLogger.Log($"Reward earned - {_reward} ({current})");
        }
    }
}
