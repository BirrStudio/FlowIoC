using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AnalyticsModule.Data.ValueObjects;
using Modules.AnalyticsModule.Enums;
using Modules.AnalyticsModule.Models;
using Modules.AnalyticsModule.Signals;

namespace Modules.AnalyticsModule.Controllers
{
    /// <summary>
    /// The consent is kept as current and goes to every Ready slot now; a slot that becomes ready
    /// later reads it first at its flush. The first consent under CD_Analytics.HoldUntilConsent ends
    /// the hold: every Ready slot is flushed - consent, identity, then the held events.
    /// </summary>
    internal class SetConsentCommand : Command
    {
        [Inject] private IAnalyticsModel _model { get; set; }
        [InjectSignal] private AnalyticsInternalSignals _signals { get; set; }

        [SignalParam] private AnalyticsConsentVO _consent { get; set; }

        public override void Execute()
        {
            bool wasHolding = _model.IsHolding;
            _model.SetConsent(_consent);
            FlowLogger.Log($"SetConsent - {_consent}");

            if (wasHolding)
            {
                // The hold ends: each ready provider is flushed the way one that just came up is -
                // the consent first, then the user id and properties, then the events in order.
                foreach (ProviderSlotVO slot in _model.Slots)
                {
                    if (slot.State == AnalyticsProviderState.Ready)
                        _signals.ProviderReady.Dispatch(slot.Provider, true);
                }

                return;
            }

            foreach (ProviderSlotVO slot in _model.Slots)
            {
                if (slot.State != AnalyticsProviderState.Ready)
                    continue;

                try
                {
                    slot.Provider.SetConsent(_consent);
                }
                catch (Exception exception)
                {
                    FlowLogger.LogError($"SetConsent - '{slot.Provider.Name}' threw: {exception.Message}");
                }
            }
        }
    }
}
