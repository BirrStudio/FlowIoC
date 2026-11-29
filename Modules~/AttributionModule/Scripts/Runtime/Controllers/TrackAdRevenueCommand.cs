using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AttributionModule.Data.ValueObjects;
using Modules.AttributionModule.Enums;
using Modules.AttributionModule.Models;

namespace Modules.AttributionModule.Controllers
{
    /// <summary>
    /// An impression's revenue, sent like an event - to a Ready provider, queued for one not up
    /// yet, dropped for a Failed one or a forgotten device - and skipped altogether while
    /// CD_Attribution.TrackAdRevenue is off.
    /// </summary>
    internal class TrackAdRevenueCommand : Command
    {
        [Inject] private IAttributionModel _model { get; set; }

        [SignalParam] private AttributionAdRevenueVO _revenue { get; set; }

        public override void Execute()
        {
            if (!_model.Settings.TrackAdRevenue)
            {
                FlowLogger.Log($"TrackAdRevenue - skipped: CD_Attribution.TrackAdRevenue is off ({_revenue}).");
                return;
            }

            if (_model.IsForgotten)
            {
                FlowLogger.Log($"TrackAdRevenue - not sent: the device was forgotten this session ({_revenue}).");
                return;
            }

            switch (_model.ProviderState)
            {
                case AttributionProviderState.Ready:
                    FlowLogger.Log($"TrackAdRevenue - {_revenue}");

                    try
                    {
                        _model.Provider.TrackAdRevenue(_revenue);
                    }
                    catch (Exception exception)
                    {
                        FlowLogger.LogError($"TrackAdRevenue - '{_model.Provider.Name}' threw: {exception.Message}");
                    }

                    return;
                case AttributionProviderState.Failed:
                    FlowLogger.Log($"TrackAdRevenue - dropped: '{_model.Provider.Name}' did not start ({_revenue}).");
                    return;
                default:
                    _model.Enqueue(PendingAttributionVO.AdRevenue(_revenue));
                    FlowLogger.Log($"TrackAdRevenue - queued until the provider starts ({_model.PendingCount} waiting): {_revenue}");
                    return;
            }
        }
    }
}
