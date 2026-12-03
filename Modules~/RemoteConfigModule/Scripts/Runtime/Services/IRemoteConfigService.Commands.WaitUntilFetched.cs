using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.Provider.Coroutine;
using UnityEngine;

namespace Modules.RemoteConfigModule.Services
{
    public partial interface IRemoteConfigService
    {
        public static partial class Commands
        {
            /// <summary>
            /// Holds a loading sequence until the launch fetch has ended, so what follows reads
            /// this launch's values: <c>.ToSequence&lt;IRemoteConfigService.Commands.WaitUntilFetched&gt;()</c>.
            /// It carries on at once when the fetch has already ended, and after FetchTimeout at
            /// the latest; a fetch that lands later still activates and announces Activated.
            /// </summary>
            [LongRetain(60)]
            public class WaitUntilFetched : Command
            {
                [Inject] private IRemoteConfigService _remoteConfig { get; set; }
                [Inject] private ICoroutineProvider _coroutines { get; set; }

                public override void Execute()
                {
                    Retain();

                    IRemoteConfigService remoteConfig = _remoteConfig;

                    if (remoteConfig.HasFetched)
                    {
                        Release();
                        return;
                    }

                    float deadline = Time.realtimeSinceStartup + (float) remoteConfig.FetchTimeout.TotalSeconds;
                    _coroutines.WaitUntil(
                        () => remoteConfig.HasFetched || Time.realtimeSinceStartup >= deadline,
                        () => Release());
                }
            }
        }
    }
}
