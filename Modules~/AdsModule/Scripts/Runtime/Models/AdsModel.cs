using System;
using FlowIoC.BaseModule.Adapters;
using FlowIoC.BaseModule.Constructables;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AdsModule.Data.UnityObjects;
using Modules.AdsModule.Data.ValueObjects;
using Modules.AdsModule.Enums;
using Modules.AdsModule.RootsContexts;
using Modules.AdsModule.Services;
using Modules.AdsModule.Shared.Data.ValueObjects;
using Modules.AdsModule.Shared.Enums;
using UnityEngine;

namespace Modules.AdsModule.Models
{
    /// <summary>
    /// PostConstruct only takes CD_Ads off the Root's adapter; the adapter reports a missing
    /// filing itself, and the defaults hold so no command ever sees null settings.
    /// </summary>
    internal class AdsModel : IAdsModel, IConstructable
    {
        [Inject(nameof(AdsServiceContext))] private GameObject _root { get; set; }

        private readonly AdSlotVO[] _slots = {new(AdFormat.Rewarded), new(AdFormat.Interstitial), new(AdFormat.Banner)};
        private int _nextToken;

        public bool IsPostConstructed { get; set; }

        public bool IsDeconstructed { get; set; }

        public AdsSettingsCVO Settings { get; private set; } = new();

        public IAdsProvider Provider { get; private set; }

        public AdsProviderState ProviderState { get; private set; }

        public bool IsInitializeRequested { get; private set; }

        public ShowVO Current { get; private set; }

        public bool AdsRemoved { get; private set; }

        public AdsConsentVO? Consent { get; private set; }

        public bool? Muted { get; private set; }

        public float LastInterstitialTime { get; private set; } = float.NegativeInfinity;

        public float LastRewardedTime { get; private set; } = float.NegativeInfinity;

        public int InterstitialsShown { get; private set; }

        public void PostConstruct()
        {
            RootAdapter adapter = _root != null ? _root.GetComponent<RootAdapter>() : null;

            if (adapter == null)
            {
                FlowLogger.LogError("AdsServiceRoot has no RootAdapter, so CD_Ads cannot be read; the defaults hold.", _root);
                return;
            }

            CD_Ads asset = adapter.GetScriptable<CD_Ads>();
            ApplySettings(asset != null ? asset.Settings : null);
        }

        /// <summary>The settings to hold; null keeps the defaults. Internal so a test sets them without an adapter.</summary>
        internal void ApplySettings(AdsSettingsCVO settings)
        {
            if (settings != null)
                Settings = settings;
        }

        public AdSlotVO GetSlot(AdFormat format)
        {
            foreach (AdSlotVO slot in _slots)
            {
                if (slot.Format == format)
                    return slot;
            }

            throw new ArgumentOutOfRangeException(nameof(format), format, "no slot for this format");
        }

        public void Plug(IAdsProvider provider)
        {
            Provider = provider;
            ProviderState = AdsProviderState.Plugged;
        }

        public void Unplug()
        {
            Provider = null;
            ProviderState = AdsProviderState.None;
            Current = null;
            BannerShown = false;
            BannerRect = Rect.zero;

            foreach (AdSlotVO slot in _slots)
            {
                slot.State = AdLoadState.Idle;
                slot.Attempt = 0;
            }
        }

        public void SetProviderState(AdsProviderState state) => ProviderState = state;

        public void RequestInitialize() => IsInitializeRequested = true;

        public ShowVO BeginShow(AdFormat format, string placement, Action<AdResultVO> done)
        {
            Current = new ShowVO(format, placement, done, ++_nextToken);
            return Current;
        }

        public void EndShow() => Current = null;

        public void SetAdsRemoved(bool removed) => AdsRemoved = removed;

        public void SetConsent(AdsConsentVO consent) => Consent = consent;

        public bool? DoNotSell { get; private set; }

        public void SetDoNotSell(bool doNotSell) => DoNotSell = doNotSell;

        public void SetMuted(bool muted) => Muted = muted;

        public void MarkInterstitialShown(float time)
        {
            LastInterstitialTime = time;
            InterstitialsShown++;
        }

        public void MarkRewardedShown(float time) => LastRewardedTime = time;

        private bool? _bannerEnabled;

        public bool BannerWanted { get; private set; }

        public string BannerPlacement { get; private set; } = string.Empty;

        public bool BannerEnabled => _bannerEnabled ?? Settings.BannerEnabled;

        public bool BannerShown { get; private set; }

        public Rect BannerRect { get; private set; }

        public BannerStateVO BannerState { get; private set; }

        public void SetBannerWanted(bool wanted, string placement)
        {
            BannerWanted = wanted;

            if (placement != null)
                BannerPlacement = placement;
        }

        public void SetBannerEnabled(bool enabled) => _bannerEnabled = enabled;

        public void SetBannerShown(bool shown) => BannerShown = shown;

        public void SetBannerRect(Rect rect) => BannerRect = rect;

        public void SetBannerState(BannerStateVO state) => BannerState = state;
    }
}