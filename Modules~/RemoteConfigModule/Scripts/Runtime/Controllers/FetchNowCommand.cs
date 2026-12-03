using System;
using Modules.RemoteConfigModule.Data.ValueObjects;

namespace Modules.RemoteConfigModule.Controllers
{
    /// <summary>The fetch a caller asked for: past the cache, whatever the interval says.</summary>
    internal class FetchNowCommand : FetchCommand
    {
        protected override TimeSpan Interval(RemoteConfigSettingsCVO settings) => TimeSpan.Zero;
    }
}
