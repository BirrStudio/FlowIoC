using System.Collections.Generic;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AnalyticsModule.Data.ValueObjects;
using Modules.AnalyticsModule.Models;

namespace Modules.AnalyticsModule.Controllers
{
    /// <summary>
    /// Once, at launch, after every plug listed on the Root has plugged: a CD_Analytics filter rule
    /// that names no plugged provider, or leaves Provider or Event empty, filters nothing, and a
    /// typo there must not do nothing silently. A warning, because the rule was written to change
    /// what an SDK receives and does not.
    /// </summary>
    internal class ReportUnmatchedFiltersCommand : Command
    {
        [Inject] private IAnalyticsModel _model { get; set; }

        public override void Execute()
        {
            List<AnalyticsFilterCVO> filters = _model.Settings.Filters;

            if (filters == null || filters.Count == 0)
                return;

            var plugged = new HashSet<string>();

            foreach (ProviderSlotVO slot in _model.Slots)
                plugged.Add(slot.Provider.Name);

            for (int i = 0; i < filters.Count; i++)
            {
                AnalyticsFilterCVO filter = filters[i];

                if (filter == null || !filter.IsComplete)
                    FlowLogger.LogWarning($"Filters - CD_Analytics rule {i} has no Provider or no Event; it filters nothing.");
                else if (!plugged.Contains(filter.Provider))
                    FlowLogger.LogWarning($"Filters - CD_Analytics rule {i} '{filter}' names provider '{filter.Provider}', which is not plugged; it filters nothing. Plugged: {(plugged.Count == 0 ? "none" : string.Join(", ", plugged))}.");
            }
        }
    }
}
