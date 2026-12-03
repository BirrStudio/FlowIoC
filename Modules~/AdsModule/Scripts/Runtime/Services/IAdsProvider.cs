using FlowIoC.ConsoleModule;
using Modules.AdsModule.Data.ValueObjects;
using Modules.AdsModule.Shared.Enums;

namespace Modules.AdsModule.Services
{
    /// <summary>
    /// One ad SDK behind the service - a mediation, so there is one. A provider is plugged by its
    /// own hosted context, is asked to initialize once the service launches (or when the game says
    /// so), and from then on loads and shows what it is told. It never decides whether an ad is
    /// shown; it reports every step to the listener it was given, on the main thread.
    /// </summary>
    public interface IAdsProvider
    {
        /// <summary>The name the console and the model show - "AppLovin MAX", "Fake".</summary>
        string Name { get; }

        /// <summary>
        /// Brings the SDK up and reports once through listener.OnInitialized. From then on every
        /// load, show, reward, close and revenue is reported to the same listener. SetConsent may
        /// have been called before this, and the provider honours it: MAX wants consent set
        /// before InitializeSdk.
        /// </summary>
        void Initialize(IAdsProviderListener listener);

        /// <summary>Asks the SDK for one ad of the format. An SDK that loads by itself reports Loaded when it has one.</summary>
        void Load(AdFormat format);

        bool IsReady(AdFormat format);

        /// <summary>Shows the loaded ad. What follows is reported: Displayed or DisplayFailed, then Closed.</summary>
        void Show(AdFormat format, string placement);

        void SetConsent(AdsConsentVO consent);

        void SetMuted(bool muted);

        /// <summary>
        /// The US "Do not sell or share my personal information" choice alone, leaving GDPR consent
        /// - and the TCF string a consent form wrote - as it is. The body here is for a plug written
        /// before the call existed: it logs that the choice is not passed on.
        /// </summary>
        void SetDoNotSell(bool doNotSell) =>
            FlowLogger.Log($"DoNotSell - '{Name}' ignores do-not-sell; this provider does not implement it.");

        /// <summary>The SDK's own debug screen - MAX's mediation debugger. A no-op where there is none.</summary>
        void ShowDebugger();

        /// <summary>
        /// Puts the loaded banner on screen - Load(AdFormat.Banner) created it - and reports where
        /// it sits through listener.OnBannerLayoutChanged. The module calls it only once the banner
        /// is loaded. The body here is for a plug written before banners: it logs that there is none.
        /// </summary>
        void ShowBanner(string placement) =>
            FlowLogger.Log($"Banner - '{Name}' has no banner; this provider does not implement it.");

        /// <summary>Takes the banner off screen and keeps it loaded, so the next show is instant.</summary>
        void HideBanner()
        {
        }
    }
}
