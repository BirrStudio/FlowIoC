using System.Collections.Generic;
using FlowIoC.BaseModule.Adapters;
using FlowIoC.BaseModule.Constructables;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AnalyticsModule.Data.UnityObjects;
using Modules.AnalyticsModule.Data.ValueObjects;
using Modules.AnalyticsModule.RootsContexts;
using Modules.AnalyticsModule.Services;
using UnityEngine;

namespace Modules.AnalyticsModule.Models
{
    /// <summary>
    /// PostConstruct takes CD_Analytics off the Root's adapter; a Root without the adapter or the
    /// asset - one placed before the asset shipped - keeps the defaults, which change nothing.
    /// </summary>
    internal class AnalyticsModel : IAnalyticsModel, IConstructable
    {
        [Inject(nameof(AnalyticsServiceContext))] private GameObject _root { get; set; }

        private readonly List<ProviderSlotVO> _slots = new();
        private readonly Dictionary<string, string> _userProperties = new();

        public bool IsPostConstructed { get; set; }

        public bool IsDeconstructed { get; set; }

        public AnalyticsSettingsCVO Settings { get; private set; } = new();

        public bool IsHolding => Settings.HoldUntilConsent && !Consent.HasValue;

        public void PostConstruct()
        {
            RootAdapter adapter = _root != null ? _root.GetComponent<RootAdapter>() : null;
            CD_Analytics asset = adapter != null ? adapter.GetScriptable<CD_Analytics>() : null;

            if (asset == null)
            {
                FlowLogger.Log("Settings - no CD_Analytics on AnalyticsServiceRoot's adapter; the defaults hold (nothing is held until consent).");
                return;
            }

            ApplySettings(asset.Settings);
        }

        /// <summary>The settings to hold; null keeps the defaults. Internal so a test sets them without an adapter.</summary>
        internal void ApplySettings(AnalyticsSettingsCVO settings)
        {
            if (settings != null)
                Settings = settings;
        }

        public IReadOnlyList<ProviderSlotVO> Slots => _slots;

        public bool IsLaunched { get; private set; }

        public string UserId { get; private set; }

        public AnalyticsConsentVO? Consent { get; private set; }

        public IReadOnlyDictionary<string, string> UserProperties => _userProperties;

        public bool TryGetSlot(IAnalyticsProvider provider, out ProviderSlotVO slot)
        {
            foreach (ProviderSlotVO candidate in _slots)
            {
                if (!ReferenceEquals(candidate.Provider, provider)) continue;

                slot = candidate;
                return true;
            }

            slot = null;
            return false;
        }

        public ProviderSlotVO Plug(IAnalyticsProvider provider)
        {
            var filters = new List<AnalyticsFilterCVO>();

            if (Settings.Filters != null)
                foreach (AnalyticsFilterCVO filter in Settings.Filters)
                    if (filter != null && filter.IsComplete && filter.Provider == provider.Name)
                        filters.Add(filter);

            var slot = new ProviderSlotVO(provider, filters);
            _slots.Add(slot);
            return slot;
        }

        public bool Unplug(IAnalyticsProvider provider)
        {
            if (!TryGetSlot(provider, out ProviderSlotVO slot))
                return false;

            _slots.Remove(slot);
            return true;
        }

        public void MarkLaunched() => IsLaunched = true;

        public void SetUserId(string userId) => UserId = userId;

        public void SetConsent(AnalyticsConsentVO consent) => Consent = consent;

        public void SetUserProperty(string name, string value) => _userProperties[name] = value;

        public void ClearIdentity()
        {
            UserId = null;
            _userProperties.Clear();
        }
    }
}
