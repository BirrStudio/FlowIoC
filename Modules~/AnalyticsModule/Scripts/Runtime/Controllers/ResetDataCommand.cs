using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AnalyticsModule.Data.ValueObjects;
using Modules.AnalyticsModule.Enums;
using Modules.AnalyticsModule.Models;

namespace Modules.AnalyticsModule.Controllers
{
    /// <summary>
    /// "Delete my data". The user id and the user properties are forgotten, so no provider is
    /// handed the old identity again; every queued event goes, because it was logged for the old
    /// player; a Ready provider resets now, and one still coming up resets first at its flush.
    /// Consent stays. A provider that throws is reported and the others still reset.
    /// </summary>
    internal class ResetDataCommand : Command
    {
        [Inject] private IAnalyticsModel _model { get; set; }

        public override void Execute()
        {
            _model.ClearIdentity();
            int dropped = 0;

            foreach (ProviderSlotVO slot in _model.Slots)
            {
                dropped += slot.ClearPending() + slot.TakeDropped();

                if (slot.State == AnalyticsProviderState.Plugged || slot.State == AnalyticsProviderState.Initializing)
                {
                    slot.ResetPending = true;
                    continue;
                }

                if (slot.State != AnalyticsProviderState.Ready)
                    continue;

                try
                {
                    slot.Provider.ResetData();
                }
                catch (Exception exception)
                {
                    FlowLogger.LogError($"ResetData - '{slot.Provider.Name}' threw: {exception.Message}");
                }
            }

            FlowLogger.Log($"ResetData - user id and user properties forgotten; {dropped} queued event(s) dropped.");
        }
    }
}
