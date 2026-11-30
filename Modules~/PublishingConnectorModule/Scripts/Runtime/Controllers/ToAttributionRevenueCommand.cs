using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.AdsModule.Shared.Data.ValueObjects;
using Modules.AttributionModule.Data.ValueObjects;

namespace Modules.PublishingConnectorModule.Controllers
{
    /// <summary>
    /// What an impression paid, as the attribution SDK's ad revenue for
    /// IAttributionService.Commands.TrackAdRevenue behind it. The source is Adjust's name for
    /// AppLovin MAX, "applovin_max_sdk"; a game on another mediation changes it here - this module
    /// is the game's once installed.
    /// </summary>
    public class ToAttributionRevenueCommand : Command
    {
        private const string SOURCE = "applovin_max_sdk";

        [SignalParam] private AdRevenueVO _revenue { get; set; }

        public override void Execute()
        {
            Retain();
            Release(new AttributionAdRevenueVO(SOURCE, _revenue.Revenue, _revenue.Currency, _revenue.Network, _revenue.UnitId,
                _revenue.Placement));
        }
    }
}
