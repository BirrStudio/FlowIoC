using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.AttributionModule.Data.ValueObjects;

namespace Modules.AttributionModule.Services
{
    public partial interface IAttributionService
    {
        public static partial class Commands
        {
            /// <summary>
            /// Sends the revenue the step before it hands on with Release(revenue) - a Connector's step
            /// that builds it from the ad module's RevenuePaid: <c>.ToSequence&lt;ToAttributionRevenueCommand&gt;().ToSequence&lt;IAttributionService.Commands.TrackAdRevenue&gt;()</c>.
            /// </summary>
            public class TrackAdRevenue : Command<AttributionAdRevenueVO>
            {
                [Inject] private IAttributionService _attribution { get; set; }

                public override void Execute(AttributionAdRevenueVO revenue) => _attribution.TrackAdRevenue(revenue);
            }
        }
    }
}
