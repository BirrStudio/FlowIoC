using System;
using System.Collections.Generic;
using AdjustSdk;
using FlowIoC.ConsoleModule;
using Modules.AttributionModule.AdjustAttributionModule.Data.ValueObjects;
using Modules.AttributionModule.AdjustAttributionModule.Enums;
using Modules.AttributionModule.Data.ValueObjects;
using Modules.AttributionModule.Services;
using UnityEngine;

namespace Modules.AttributionModule.AdjustAttributionModule.Services
{
    /// <summary>
    /// The Adjust Unity SDK 5.x behind the socket. The app token comes from CD_AdjustAttribution
    /// for the running store; the Editor and a Development Build report to Sandbox, a release build
    /// to the asset's environment. Adjust v5 has no start callback, so the provider is ready once
    /// InitSdk is called. The privacy calls reach Adjust before InitSdk when the module hands them
    /// over early - Adjust queues them and applies them at start. Every Adjust call is a no-op in
    /// the Editor, where only the log lines show.
    /// </summary>
    public class AdjustAttributionProvider : IAttributionProvider
    {
        private const string DMA_PARTNER = "google_dma";

        private readonly AdjustAttributionSettingsCVO _settings;
        private readonly Dictionary<string, string> _tokens = new();

        public AdjustAttributionProvider(AdjustAttributionSettingsCVO settings)
        {
            _settings = settings ?? new AdjustAttributionSettingsCVO();

            foreach (AdjustEventCVO row in _settings.Events)
            {
                if (row == null || string.IsNullOrEmpty(row.Name))
                    continue;

                _tokens[row.Name] = row.Token ?? string.Empty;
            }
        }

        public string Name => "Adjust";

        public void Initialize(Action<bool> ready)
        {
            string appToken = Application.platform == RuntimePlatform.IPhonePlayer ? _settings.IosAppToken : _settings.AndroidAppToken;

            if (string.IsNullOrEmpty(appToken))
            {
                FlowLogger.LogError($"Initialize - CD_AdjustAttribution has no app token for {Application.platform}; Adjust is not started. File the asset in AttributionServiceRoot's Shared Scriptables and fill it.");
                ready(false);
                return;
            }

            bool development = Debug.isDebugBuild;
            AdjustEnvironment environment = development || _settings.ReleaseEnvironment == AdjustReleaseEnvironment.Sandbox
                ? AdjustEnvironment.Sandbox
                : AdjustEnvironment.Production;

            var config = new AdjustConfig(appToken, environment);
            config.LogLevel = development ? AdjustLogLevel.Verbose : AdjustLogLevel.Warn;

            if (_settings.AttConsentWaitingIntervalSeconds > 0)
                config.AttConsentWaitingInterval = _settings.AttConsentWaitingIntervalSeconds;

            FlowLogger.Log($"Initialize - Adjust, {environment}");
            Adjust.InitSdk(config);
            ready(true);
        }

        public void TrackEvent(string name)
        {
            if (!_tokens.TryGetValue(name, out string token) || string.IsNullOrEmpty(token))
            {
                FlowLogger.Log($"TrackEvent - '{name}' has no Adjust token in CD_AdjustAttribution; logged and not sent.");
                return;
            }

            Adjust.TrackEvent(new AdjustEvent(token));
        }

        public void TrackAdRevenue(AttributionAdRevenueVO revenue)
        {
            var adRevenue = new AdjustAdRevenue(revenue.Source);
            adRevenue.SetRevenue(revenue.Revenue, revenue.Currency);
            adRevenue.AdRevenueNetwork = revenue.Network;
            adRevenue.AdRevenueUnit = revenue.Unit;
            adRevenue.AdRevenuePlacement = revenue.Placement;
            Adjust.TrackAdRevenue(adRevenue);
        }

        public void SetThirdPartySharing(bool enabled) => Adjust.TrackThirdPartySharing(new AdjustThirdPartySharing(enabled));

        public void SetGoogleDma(GoogleDmaVO dma)
        {
            var sharing = new AdjustThirdPartySharing(null);
            sharing.AddGranularOption(DMA_PARTNER, "eea", Bit(dma.Eea));
            sharing.AddGranularOption(DMA_PARTNER, "ad_personalization", Bit(dma.AdPersonalization));
            sharing.AddGranularOption(DMA_PARTNER, "ad_user_data", Bit(dma.AdUserData));
            Adjust.TrackThirdPartySharing(sharing);
        }

        public void ForgetDevice() => Adjust.GdprForgetMe();

        private static string Bit(bool value) => value ? "1" : "0";
    }
}
