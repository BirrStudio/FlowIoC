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
    /// An event: sent to a Ready provider, queued for one not up yet - or for none plugged yet -
    /// and dropped for a Failed one or a forgotten device. An event with no name is refused.
    /// </summary>
    internal class TrackEventCommand : Command
    {
        [Inject] private IAttributionModel _model { get; set; }

        [SignalParam] private string _name { get; set; }

        public override void Execute()
        {
            if (string.IsNullOrEmpty(_name))
            {
                FlowLogger.LogError("TrackEvent - an event with no name was refused.");
                return;
            }

            if (_model.IsForgotten)
            {
                FlowLogger.Log($"TrackEvent - '{_name}' not sent: the device was forgotten this session.");
                return;
            }

            switch (_model.ProviderState)
            {
                case AttributionProviderState.Ready:
                    FlowLogger.Log($"TrackEvent - {_name}");

                    try
                    {
                        _model.Provider.TrackEvent(_name);
                    }
                    catch (Exception exception)
                    {
                        FlowLogger.LogError($"TrackEvent - '{_model.Provider.Name}' threw on '{_name}': {exception.Message}");
                    }

                    return;
                case AttributionProviderState.Failed:
                    FlowLogger.Log($"TrackEvent - '{_name}' dropped: '{_model.Provider.Name}' did not start.");
                    return;
                default:
                    // Past the cap the oldest send goes; the count is reported once, at the flush.
                    _model.Enqueue(PendingAttributionVO.Event(_name));
                    FlowLogger.Log($"TrackEvent - {_name} queued until the provider starts ({_model.PendingCount} waiting).");
                    return;
            }
        }
    }
}
