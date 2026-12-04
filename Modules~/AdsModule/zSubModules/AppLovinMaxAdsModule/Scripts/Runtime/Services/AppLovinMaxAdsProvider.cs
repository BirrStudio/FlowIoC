using FlowIoC.ConsoleModule;
using Modules.AdsModule.AppLovinMaxAdsModule.Data.UnityObjects;
using Modules.AdsModule.Constants;
using Modules.AdsModule.Data.ValueObjects;
using Modules.AdsModule.Services;
using Modules.AdsModule.Shared.Data.ValueObjects;
using Modules.AdsModule.Shared.Enums;
using UnityEngine;

namespace Modules.AdsModule.AppLovinMaxAdsModule.Services
{
    /// <summary>
    /// AppLovin MAX behind the socket, a port of WayOfKings' AdServiceSub, compiled against MAX 8.7.1.
    /// The SDK key is the Integration Manager's; the ad unit ids come from CD_AppLovinMaxAds
    /// for the running store. Every MAX callback arrives on the main thread (MaxEventExecutor)
    /// and is handed to the listener one to one. In the Editor MAX shows its stub ads, so the
    /// whole path runs without a phone.
    /// </summary>
    public class AppLovinMaxAdsProvider : IAdsProvider
    {
        private const string PROVIDER_NAME = "AppLovin MAX";
        private const string CURRENCY = "USD";

        private readonly string _rewardedUnitId;
        private readonly string _interstitialUnitId;
        private readonly string _bannerUnitId;
        private bool _bannerCreated;
        private bool _bannerUnitsNoted;
        private IAdsProviderListener _listener;
        private bool _subscribed;
        private bool _ageRestrictedNoted;

        public string Name => PROVIDER_NAME;

        public AppLovinMaxAdsProvider(CD_AppLovinMaxAds units)
        {
            bool ios = Application.platform == RuntimePlatform.IPhonePlayer;
            _rewardedUnitId = units == null ? string.Empty : (ios ? units.Rewarded.Ios : units.Rewarded.Android) ?? string.Empty;
            _interstitialUnitId = units == null ? string.Empty : (ios ? units.Interstitial.Ios : units.Interstitial.Android) ?? string.Empty;
            _bannerUnitId = units == null ? string.Empty : (ios ? units.Banner.Ios : units.Banner.Android) ?? string.Empty;
        }

        public void Initialize(IAdsProviderListener listener)
        {
            _listener = listener;

            if (_rewardedUnitId.Length == 0 && _interstitialUnitId.Length == 0)
            {
                FlowLogger.Log("Initialize - no ad unit id at all; CD_AppLovinMaxAds is missing from AdsServiceRoot's Shared Scriptables or empty. Nothing to initialize.");
                listener.OnInitialized(false);
                return;
            }

            if (_rewardedUnitId.Length == 0)
                FlowLogger.LogError($"Initialize - CD_AppLovinMaxAds has no Rewarded ad unit id for {Application.platform}; rewarded ads will never load.");

            if (_interstitialUnitId.Length == 0)
                FlowLogger.LogError($"Initialize - CD_AppLovinMaxAds has no Interstitial ad unit id for {Application.platform}; interstitials will never load.");

            // MAX raises some events - revenue among them - on a background thread unless told
            // otherwise, and a signal dispatched there runs Commands off Unity's main thread. Read
            // per event, so it holds even when something else initialized MAX first.
            MaxSdkBase.InvokeEventsOnUnityMainThread = true;

            Subscribe();
            MaxSdk.SetVerboseLogging(Debug.isDebugBuild);

            if (MaxSdk.IsInitialized())
            {
                FlowLogger.Log("Initialize - MAX was already up.");
                listener.OnInitialized(true);
                return;
            }

            MaxSdkCallbacks.OnSdkInitializedEvent += OnSdkInitialized;
            MaxSdk.InitializeSdk();
        }

        public void Load(AdFormat format)
        {
            string unitId = UnitIdOf(format);

            if (format == AdFormat.Banner)
            {
                LoadBanner();
                return;
            }

            if (unitId.Length == 0)
            {
                FlowLogger.Log($"Load - {format} skipped: no ad unit id.");
                return;
            }

            if (format == AdFormat.Rewarded)
                MaxSdk.LoadRewardedAd(unitId);
            else
                MaxSdk.LoadInterstitial(unitId);
        }

        public bool IsReady(AdFormat format)
        {
            string unitId = UnitIdOf(format);

            if (unitId.Length == 0)
                return false;

            if (format == AdFormat.Banner)
                return _bannerCreated;

            return format == AdFormat.Rewarded ? MaxSdk.IsRewardedAdReady(unitId) : MaxSdk.IsInterstitialReady(unitId);
        }

        public void Show(AdFormat format, string placement)
        {
            string unitId = UnitIdOf(format);

            if (format == AdFormat.Rewarded)
                MaxSdk.ShowRewardedAd(unitId, placement);
            else
                MaxSdk.ShowInterstitial(unitId, placement);
        }

        public void SetConsent(AdsConsentVO consent)
        {
            MaxSdk.SetHasUserConsent(consent.HasUserConsent);
            MaxSdk.SetDoNotSell(consent.DoNotSell);

            if (consent.IsAgeRestricted && !_ageRestrictedNoted)
            {
                _ageRestrictedNoted = true;
                FlowLogger.Log("Consent - MAX 8 takes the age-restricted flag from its dashboard, not from code; noted and not sent.");
            }
        }

        /// <summary>Do-not-sell alone: SetHasUserConsent is left as MAX's own consent flow, or the TCF string, set it.</summary>
        public void SetDoNotSell(bool doNotSell) => MaxSdk.SetDoNotSell(doNotSell);

        public void SetMuted(bool muted) => MaxSdk.SetMuted(muted);

        public void ShowDebugger() => MaxSdk.ShowMediationDebugger();

        /// <summary>
        /// The banner is created adaptive at the bottom centre and hidden, and MAX loads and
        /// refreshes it by itself from then on; each landed load is reported as Loaded. A retry
        /// after a failed load destroys it and creates it again. With no id for this store the
        /// module is told once, with the reason it does not retry.
        /// </summary>
        private void LoadBanner()
        {
            if (_bannerUnitId.Length == 0)
            {
                _listener.OnLoadFailed(AdFormat.Banner, AdsErrors.NoAdUnitId);
                return;
            }

            // A later load is the module's retry after a failure. MaxSdk.LoadBanner cannot serve it:
            // the banner is hidden, HideBanner pauses MAX's auto-refresh, and MAX ignores a manual
            // load then ("Auto-refresh will resume when the BANNER ad is shown") with no callback,
            // so the slot waited in Loading for the rest of the session. A banner made afresh
            // starts its own first load, which reports back either way.
            if (_bannerCreated)
                MaxSdk.DestroyBanner(_bannerUnitId);

            _bannerCreated = true;
            MaxSdk.CreateBanner(_bannerUnitId, new MaxSdkBase.AdViewConfiguration(MaxSdkBase.AdViewPosition.BottomCenter) {IsAdaptive = true});
            MaxSdk.SetBannerBackgroundColor(_bannerUnitId, Color.clear);
            MaxSdk.HideBanner(_bannerUnitId);
        }

        public void ShowBanner(string placement)
        {
            if (_bannerUnitId.Length == 0)
                return;

            MaxSdk.SetBannerPlacement(_bannerUnitId, placement);
            MaxSdk.ShowBanner(_bannerUnitId);
            _listener.OnBannerLayoutChanged(BannerScreenRect());
        }

        public void HideBanner()
        {
            if (_bannerUnitId.Length != 0)
                MaxSdk.HideBanner(_bannerUnitId);
        }

        /// <summary>
        /// Where the banner sits, in screen pixels from the bottom left. MAX's layout is top-left
        /// based and its docs leave the unit open, so the unit is read off the width: a full-width
        /// adaptive banner is Screen.width wide, so Screen.width over the layout's width is the scale.
        /// With no layout - the Editor's stub - it is a bottom strip as high as MAX's adaptive
        /// height. The raw value is logged once so a device run shows which case it was.
        /// </summary>
        private Rect BannerScreenRect()
        {
            float density = Mathf.Max(1f, MaxSdkUtils.GetScreenDensity());
            Rect raw = MaxSdk.GetBannerLayout(_bannerUnitId);

            if (!_bannerUnitsNoted)
            {
                _bannerUnitsNoted = true;
                FlowLogger.Log($"Banner - MAX layout {raw}, density {density}, screen {Screen.width}x{Screen.height}");
            }

            if (raw.width <= 0f || raw.height <= 0f)
                return new Rect(0f, 0f, Screen.width, MaxSdkUtils.GetAdaptiveBannerHeight() * density);

            // The adaptive banner spans the screen's width, so the width gives the scale from MAX's
            // unit to Screen pixels - whatever the unit is, and with Resolution Scaling on too.
            float scale = Screen.width / raw.width;
            float height = raw.height * scale;
            return new Rect(raw.x * scale, Screen.height - raw.y * scale - height, raw.width * scale, height);
        }

        private string UnitIdOf(AdFormat format) => format switch
        {
            AdFormat.Rewarded => _rewardedUnitId,
            AdFormat.Interstitial => _interstitialUnitId,
            _ => _bannerUnitId
        };

        private void OnSdkInitialized(MaxSdkBase.SdkConfiguration configuration)
        {
            MaxSdkCallbacks.OnSdkInitializedEvent -= OnSdkInitialized;

            if (configuration.IsSuccessfullyInitialized)
                FlowLogger.Log($"Initialize - MAX is up; country {configuration.CountryCode}.");
            else
                FlowLogger.LogError("Initialize - MAX reported it did not initialize; check the SDK key in AppLovin's Integration Manager.");

            _listener.OnInitialized(configuration.IsSuccessfullyInitialized);
        }

        private void Subscribe()
        {
            if (_subscribed)
                return;

            _subscribed = true;

            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += OnRewardedLoaded;
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += OnRewardedLoadFailed;
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnRewardedDisplayed;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += OnRewardedDisplayFailed;
            MaxSdkCallbacks.Rewarded.OnAdClickedEvent += OnRewardedClicked;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnRewardedReceivedReward;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += OnRewardedHidden;
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnRewardedRevenuePaid;

            MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += OnInterstitialLoaded;
            MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += OnInterstitialLoadFailed;
            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += OnInterstitialDisplayed;
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += OnInterstitialDisplayFailed;
            MaxSdkCallbacks.Interstitial.OnAdClickedEvent += OnInterstitialClicked;
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += OnInterstitialHidden;
            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += OnInterstitialRevenuePaid;

            MaxSdkCallbacks.Banner.OnAdLoadedEvent += OnBannerLoaded;
            MaxSdkCallbacks.Banner.OnAdLoadFailedEvent += OnBannerLoadFailed;
            MaxSdkCallbacks.Banner.OnAdClickedEvent += OnBannerClicked;
            MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += OnBannerRevenuePaid;
        }

        private void OnRewardedLoaded(string unitId, MaxSdkBase.AdInfo info) => _listener.OnLoaded(AdFormat.Rewarded);
        private void OnRewardedLoadFailed(string unitId, MaxSdkBase.ErrorInfo error) => _listener.OnLoadFailed(AdFormat.Rewarded, Describe(error));
        private void OnRewardedDisplayed(string unitId, MaxSdkBase.AdInfo info) => _listener.OnDisplayed(AdFormat.Rewarded);
        private void OnRewardedDisplayFailed(string unitId, MaxSdkBase.ErrorInfo error, MaxSdkBase.AdInfo info) => _listener.OnDisplayFailed(AdFormat.Rewarded, Describe(error));
        private void OnRewardedClicked(string unitId, MaxSdkBase.AdInfo info) => _listener.OnClicked(AdFormat.Rewarded);
        private void OnRewardedReceivedReward(string unitId, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo info) => _listener.OnRewardEarned(new AdRewardVO(reward.Label, reward.Amount));
        private void OnRewardedHidden(string unitId, MaxSdkBase.AdInfo info) => _listener.OnClosed(AdFormat.Rewarded);
        private void OnRewardedRevenuePaid(string unitId, MaxSdkBase.AdInfo info) => _listener.OnRevenuePaid(Revenue(AdFormat.Rewarded, info));

        private void OnInterstitialLoaded(string unitId, MaxSdkBase.AdInfo info) => _listener.OnLoaded(AdFormat.Interstitial);
        private void OnInterstitialLoadFailed(string unitId, MaxSdkBase.ErrorInfo error) => _listener.OnLoadFailed(AdFormat.Interstitial, Describe(error));
        private void OnInterstitialDisplayed(string unitId, MaxSdkBase.AdInfo info) => _listener.OnDisplayed(AdFormat.Interstitial);
        private void OnInterstitialDisplayFailed(string unitId, MaxSdkBase.ErrorInfo error, MaxSdkBase.AdInfo info) => _listener.OnDisplayFailed(AdFormat.Interstitial, Describe(error));
        private void OnInterstitialClicked(string unitId, MaxSdkBase.AdInfo info) => _listener.OnClicked(AdFormat.Interstitial);
        private void OnInterstitialHidden(string unitId, MaxSdkBase.AdInfo info) => _listener.OnClosed(AdFormat.Interstitial);
        private void OnInterstitialRevenuePaid(string unitId, MaxSdkBase.AdInfo info) => _listener.OnRevenuePaid(Revenue(AdFormat.Interstitial, info));

        private void OnBannerLoaded(string unitId, MaxSdkBase.AdInfo info) => _listener.OnLoaded(AdFormat.Banner);
        private void OnBannerLoadFailed(string unitId, MaxSdkBase.ErrorInfo error) => _listener.OnLoadFailed(AdFormat.Banner, Describe(error));
        private void OnBannerClicked(string unitId, MaxSdkBase.AdInfo info) => _listener.OnClicked(AdFormat.Banner);
        private void OnBannerRevenuePaid(string unitId, MaxSdkBase.AdInfo info) => _listener.OnRevenuePaid(Revenue(AdFormat.Banner, info));

        private AdRevenueVO Revenue(AdFormat format, MaxSdkBase.AdInfo info) =>
            new(PROVIDER_NAME, format, info.Placement, info.NetworkName, info.AdUnitIdentifier, info.Revenue, CURRENCY, info.RevenuePrecision);

        private string Describe(MaxSdkBase.ErrorInfo error) => error == null ? "unknown error" : $"{error.Code}: {error.Message}";
    }
}
