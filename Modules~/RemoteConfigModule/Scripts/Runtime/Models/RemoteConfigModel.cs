using System.Collections.Generic;
using FlowIoC.BaseModule.Adapters;
using FlowIoC.BaseModule.Constructables;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.RemoteConfigModule.Data.UnityObjects;
using Modules.RemoteConfigModule.Data.ValueObjects;
using Modules.RemoteConfigModule.RootsContexts;
using Modules.RemoteConfigModule.Services;
using UnityEngine;

namespace Modules.RemoteConfigModule.Models
{
    /// <summary>
    /// PostConstruct only takes CD_RemoteConfig off the Root's adapter; the adapter reports a
    /// missing filing itself, and the defaults hold so no command ever sees null settings.
    /// </summary>
    internal class RemoteConfigModel : IRemoteConfigModel, IConstructable
    {
        [Inject(nameof(RemoteConfigServiceContext))] private GameObject _root { get; set; }

        private Dictionary<string, string> _activeValues = new();

        public bool IsPostConstructed { get; set; }

        public bool IsDeconstructed { get; set; }

        public RemoteConfigSettingsCVO Settings { get; private set; } = new();

        public IRemoteConfigProvider Provider { get; private set; }

        public bool ProviderReady { get; private set; }

        public IReadOnlyDictionary<string, string> ActiveValues => _activeValues;

        public RemoteConfigStatusVO Status { get; private set; }

        public bool HasFetched { get; private set; }

        public void PostConstruct()
        {
            RootAdapter adapter = _root != null ? _root.GetComponent<RootAdapter>() : null;

            if (adapter == null)
            {
                FlowLogger.LogError("RemoteConfigServiceRoot has no RootAdapter, so CD_RemoteConfig cannot be read; the defaults hold.", _root);
                return;
            }

            CD_RemoteConfig asset = adapter.GetScriptable<CD_RemoteConfig>();
            ApplySettings(asset != null ? asset.Settings : null);
        }

        /// <summary>The settings to hold; null keeps the defaults. Internal so a test sets them without an adapter.</summary>
        internal void ApplySettings(RemoteConfigSettingsCVO settings)
        {
            if (settings != null)
                Settings = settings;
        }

        public void Plug(IRemoteConfigProvider provider)
        {
            Provider = provider;
            ProviderReady = false;
        }

        public void Unplug()
        {
            Provider = null;
            ProviderReady = false;
        }

        public void SetProviderReady(bool ready) => ProviderReady = ready;

        public IReadOnlyDictionary<string, string> Compose(IReadOnlyDictionary<string, string> providerValues)
        {
            var values = new Dictionary<string, string>();

            if (providerValues != null)
            {
                foreach (KeyValuePair<string, string> pair in providerValues)
                    if (pair.Key != null && pair.Value != null)
                        values[pair.Key] = pair.Value;
            }

#if UNITY_EDITOR
            if (Settings.EditorValues != null)
            {
                foreach (RemoteConfigEntryCVO entry in Settings.EditorValues)
                    if (entry != null && !string.IsNullOrEmpty(entry.Key))
                        values[entry.Key] = entry.Value ?? string.Empty;
            }
#endif

            return values;
        }

        public bool SetActiveValues(IReadOnlyDictionary<string, string> values)
        {
            if (values == null)
                values = new Dictionary<string, string>();

            if (values.Count == _activeValues.Count)
            {
                bool same = true;

                foreach (KeyValuePair<string, string> pair in values)
                {
                    if (!_activeValues.TryGetValue(pair.Key, out string held) || held != pair.Value)
                    {
                        same = false;
                        break;
                    }
                }

                if (same)
                    return false;
            }

            _activeValues = new Dictionary<string, string>();

            foreach (KeyValuePair<string, string> pair in values)
                _activeValues[pair.Key] = pair.Value;

            return true;
        }

        public void SetStatus(RemoteConfigStatusVO status) => Status = status;

        public void MarkFetched() => HasFetched = true;
    }
}
