using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.Provider.Coroutine;
using FlowIoC.ConsoleModule;
using Modules.AdsModule.Data.ValueObjects;
using Modules.AdsModule.Models;
using Modules.AdsModule.Shared.Enums;
using UnityEngine;

namespace Modules.AdsModule.Controllers
{
    /// <summary>
    /// A network may report the reward just after the close. A rewarded ad that closed without its
    /// reward is given CD_Ads' LateRewardWaitSeconds before the close is judged; the reward ends the
    /// wait the moment it arrives, and every other close goes straight on. A show answered
    /// meanwhile - its provider unplugged - stops the sequence: there is nothing left to finish.
    /// </summary>
    internal class WaitForLateRewardCommand : Command
    {
        [Inject] private IAdsModel _model { get; set; }
        [Inject] private ICoroutineProvider _coroutines { get; set; }

        [SignalParam] private AdFormat _format { get; set; }

        public override void Execute()
        {
            ShowVO show = _model.Current;
            float wait = _model.Settings.LateRewardWaitSeconds;

            if (_format != AdFormat.Rewarded || show == null || show.Format != _format || show.Rewarded || wait <= 0f)
                return;

            Retain();
            float closedAt = Time.realtimeSinceStartup;
            FlowLogger.Log($"Closed - {show} without its reward; waiting up to {wait:0.##} s for it.");

            _coroutines.WaitUntil(
                () => show.Rewarded || _model.Current != show || Time.realtimeSinceStartup - closedAt >= wait,
                () =>
                {
                    if (_model.Current != show)
                    {
                        Stop();
                        return;
                    }

                    if (show.Rewarded)
                        FlowLogger.Log($"Closed - {show}: the reward came {Time.realtimeSinceStartup - closedAt:0.00} s after the close.");

                    Release();
                });
        }
    }
}
