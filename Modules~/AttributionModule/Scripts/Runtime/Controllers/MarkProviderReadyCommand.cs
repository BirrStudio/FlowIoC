using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AttributionModule.Data.ValueObjects;
using Modules.AttributionModule.Enums;
using Modules.AttributionModule.Models;
using Modules.AttributionModule.Services;

namespace Modules.AttributionModule.Controllers
{
    /// <summary>
    /// The provider's answer. Ready: the queue goes out oldest first - unless the device was
    /// forgotten, which emptied it. Not ready: Failed, the queue dropped with one line saying how
    /// many. A send that throws is reported and the flush carries on.
    /// </summary>
    internal class MarkProviderReadyCommand : Command
    {
        [Inject] private IAttributionModel _model { get; set; }

        [SignalParam] private bool _ready { get; set; }

        public override void Execute()
        {
            IAttributionProvider provider = _model.Provider;

            if (provider == null)
            {
                FlowLogger.Log("Initialize - a provider answered after it was unplugged; ignored.");
                return;
            }

            if (!_ready)
            {
                _model.SetProviderState(AttributionProviderState.Failed);
                int dropped = _model.ClearPending();
                FlowLogger.LogError($"Initialize - '{provider.Name}' reported it is not usable; {dropped} queued send(s) dropped and nothing will be attributed.");
                return;
            }

            _model.SetProviderState(AttributionProviderState.Ready);
            int capDropped = _model.TakeDropped();

            FlowLogger.Log(capDropped > 0
                ? $"Initialize - {provider.Name} is ready; {capDropped} event(s) were dropped by the queue cap while it came up, {_model.PendingCount} follow."
                : $"Initialize - {provider.Name} is ready; {_model.PendingCount} queued send(s) follow.");

            while (_model.TryDequeue(out PendingAttributionVO pending))
            {
                PendingAttributionVO current = pending;

                try
                {
                    if (current.IsRevenue)
                        provider.TrackAdRevenue(current.Revenue.Value);
                    else
                        provider.TrackEvent(current.EventName);
                }
                catch (Exception exception)
                {
                    FlowLogger.LogError($"Initialize - '{provider.Name}' threw sending a queued {(current.IsRevenue ? "ad revenue" : "event '" + current.EventName + "'")}: {exception.Message}");
                }
            }
        }
    }
}
