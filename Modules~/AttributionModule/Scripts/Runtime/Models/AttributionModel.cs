using System.Collections.Generic;
using FlowIoC.BaseModule.Adapters;
using FlowIoC.BaseModule.Constructables;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AttributionModule.Data.UnityObjects;
using Modules.AttributionModule.Data.ValueObjects;
using Modules.AttributionModule.Enums;
using Modules.AttributionModule.RootsContexts;
using Modules.AttributionModule.Services;
using UnityEngine;

namespace Modules.AttributionModule.Models
{
    /// <summary>
    /// PostConstruct takes CD_Attribution off the Root's adapter; a missing filing keeps the
    /// defaults. The queue is capped so an SDK that never starts cannot grow it for ever; past the
    /// cap the oldest send goes, and the count is reported once at the flush.
    /// </summary>
    internal class AttributionModel : IAttributionModel, IConstructable
    {
        [Inject(nameof(AttributionServiceContext))] private GameObject _root { get; set; }

        private readonly Queue<PendingAttributionVO> _pending = new();
        private int _dropped;

        public bool IsPostConstructed { get; set; }

        public bool IsDeconstructed { get; set; }

        public AttributionSettingsCVO Settings { get; private set; } = new();

        public IAttributionProvider Provider { get; private set; }

        public AttributionProviderState ProviderState { get; private set; }

        public bool IsInitializeRequested { get; private set; }

        public bool? ThirdPartySharing { get; private set; }

        public GoogleDmaVO? GoogleDma { get; private set; }

        public bool IsForgotten { get; private set; }

        public int PendingCount => _pending.Count;

        public void PostConstruct()
        {
            RootAdapter adapter = _root != null ? _root.GetComponent<RootAdapter>() : null;

            if (adapter == null)
            {
                FlowLogger.LogError("AttributionServiceRoot has no RootAdapter, so CD_Attribution cannot be read; the defaults hold.", _root);
                return;
            }

            CD_Attribution asset = adapter.GetScriptable<CD_Attribution>();
            ApplySettings(asset != null ? asset.Settings : null);
        }

        /// <summary>The settings to hold; null keeps the defaults. Internal so a test sets them without an adapter.</summary>
        internal void ApplySettings(AttributionSettingsCVO settings)
        {
            if (settings != null)
                Settings = settings;
        }

        public void Plug(IAttributionProvider provider)
        {
            Provider = provider;
            ProviderState = AttributionProviderState.Plugged;
        }

        public void Unplug()
        {
            Provider = null;
            ProviderState = AttributionProviderState.None;
        }

        public void SetProviderState(AttributionProviderState state) => ProviderState = state;

        public void RequestInitialize() => IsInitializeRequested = true;

        public void SetThirdPartySharing(bool enabled) => ThirdPartySharing = enabled;

        public void SetGoogleDma(GoogleDmaVO dma) => GoogleDma = dma;

        public void MarkForgotten() => IsForgotten = true;

        public bool Enqueue(PendingAttributionVO pending)
        {
            bool dropped = false;

            if (_pending.Count >= IAttributionModel.PENDING_CAP)
            {
                _pending.Dequeue();
                _dropped++;
                dropped = true;
            }

            _pending.Enqueue(pending);
            return dropped;
        }

        public bool TryDequeue(out PendingAttributionVO pending)
        {
            if (_pending.Count == 0)
            {
                pending = default;
                return false;
            }

            pending = _pending.Dequeue();
            return true;
        }

        public int ClearPending()
        {
            int count = _pending.Count + _dropped;
            _pending.Clear();
            _dropped = 0;
            return count;
        }

        public int TakeDropped()
        {
            int dropped = _dropped;
            _dropped = 0;
            return dropped;
        }
    }
}
