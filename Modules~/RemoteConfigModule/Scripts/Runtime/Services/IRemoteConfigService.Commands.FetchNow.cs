using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;

namespace Modules.RemoteConfigModule.Services
{
    public partial interface IRemoteConfigService
    {
        public static partial class Commands
        {
            /// <summary>
            /// Fetches past the cache and activates, holding the sequence until the fetch has
            /// ended: <c>.ToSequence&lt;IRemoteConfigService.Commands.FetchNow&gt;()</c>. Every outcome
            /// carries on; what failed is in Status.
            /// </summary>
            [DebugOption("Remote Config", "Fetch now")]
            [LongRetain(60)]
            public class FetchNow : Command
            {
                [Inject] private IRemoteConfigService _remoteConfig { get; set; }

                public override void Execute()
                {
                    Retain();
                    _remoteConfig.FetchNow(_ => Release());
                }
            }
        }
    }
}
