using System.Collections.Generic;
using Modules.RemoteConfigModule.Data.ValueObjects;
using Modules.RemoteConfigModule.Services;

namespace Modules.RemoteConfigModule.Models
{
    internal interface IRemoteConfigModel
    {
        RemoteConfigSettingsCVO Settings { get; }

        IRemoteConfigProvider Provider { get; }

        /// <summary>The provider's Initialize answered true.</summary>
        bool ProviderReady { get; }

        IReadOnlyDictionary<string, string> ActiveValues { get; }

        RemoteConfigStatusVO Status { get; }

        bool HasFetched { get; }

        void Plug(IRemoteConfigProvider provider);

        void Unplug();

        void SetProviderReady(bool ready);

        /// <summary>The provider's values with the editor values on top, in the Editor; the provider's alone in a build.</summary>
        IReadOnlyDictionary<string, string> Compose(IReadOnlyDictionary<string, string> providerValues);

        /// <summary>Holds the values; false when they are the ones already held.</summary>
        bool SetActiveValues(IReadOnlyDictionary<string, string> values);

        void SetStatus(RemoteConfigStatusVO status);

        void MarkFetched();
    }
}
