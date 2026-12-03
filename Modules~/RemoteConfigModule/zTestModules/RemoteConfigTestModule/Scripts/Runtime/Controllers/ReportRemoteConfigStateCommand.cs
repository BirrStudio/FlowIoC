#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.RemoteConfigModule.RemoteConfigTestModule.Signals;
using Modules.RemoteConfigModule.Services;

namespace Modules.RemoteConfigModule.RemoteConfigTestModule.Controllers
{
    /// <summary>What the service answers, as the lines the label shows.</summary>
    public class ReportRemoteConfigStateCommand : Command
    {
        [Inject] private IRemoteConfigService _remoteConfig { get; set; }
        [InjectSignal] private RemoteConfigTestInternalSignals _signals { get; set; }

        public override void Execute()
        {
            var text = new StringBuilder();
            text.Append("Fetched: ").Append(_remoteConfig.HasFetched ? "yes" : "no")
                .Append("   Last fetch: ").Append(_remoteConfig.Status).Append('\n');

            bool cap = _remoteConfig.TryGetBool("rc_banner_enabled", out bool bannerEnabled);
            text.Append("rc_banner_enabled as bool: ").Append(cap ? bannerEnabled.ToString() : "no value").Append('\n');
            text.Append("missing_key: ").Append(_remoteConfig.GetString("missing_key") ?? "null").Append('\n');
            text.Append("Active values:\n");

            foreach (KeyValuePair<string, string> pair in _remoteConfig.ActiveValues.OrderBy(pair => pair.Key, StringComparer.Ordinal))
                text.Append("  ").Append(pair.Key).Append(" = ").Append(pair.Value).Append('\n');

            _signals.StateChanged.Dispatch(text.ToString());
        }
    }
}

#endif
