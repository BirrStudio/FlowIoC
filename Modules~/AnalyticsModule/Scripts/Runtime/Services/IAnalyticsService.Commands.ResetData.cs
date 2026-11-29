using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;

namespace Modules.AnalyticsModule.Services
{
    public partial interface IAnalyticsService
    {
        public static partial class Commands
        {
            /// <summary>
            /// "Delete my data": every provider forgets the device's analytics data and identity,
            /// <c>.ToSequence&lt;IAnalyticsService.Commands.ResetData&gt;()</c>. Firebase also gets a new
            /// app instance id; what its servers already hold is not touched.
            /// </summary>
            [DebugOption("Analytics", "Reset data")]
            public class ResetData : Command
            {
                [Inject] private IAnalyticsService _analytics { get; set; }

                public override void Execute() => _analytics.ResetData();
            }
        }
    }
}
