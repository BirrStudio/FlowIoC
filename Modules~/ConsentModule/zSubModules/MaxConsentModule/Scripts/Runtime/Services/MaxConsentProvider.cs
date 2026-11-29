using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FlowIoC.ConsoleModule;
using Modules.ConsentModule.Services;
using Modules.ConsentModule.Shared.Enums;
using UnityEngine;

namespace Modules.ConsentModule.MaxConsentModule.Services
{
    /// <summary>
    /// AppLovin MAX's Terms and Privacy Policy flow behind both sockets. It shows nothing itself:
    /// MAX shows Google UMP and, on iOS, the ATT prompt inside <c>MaxSdk.InitializeSdk</c>, which the
    /// Ads module calls. So each request waits for MAX to be up - or answers at once when it already
    /// is, as after a scene reload - and reads what MAX gathered: the geography, the TCF answer the
    /// form wrote, the ATT status and the country. Every answer is returned on the main thread it
    /// was asked from.
    /// </summary>
    public class MaxConsentProvider : ITcfConsentProvider, ICountryConsentProvider, ITrackingProvider
    {
        private const string PROVIDER_NAME = "AppLovin MAX";
        private const int SLOW_INIT_MILLISECONDS = 10000;

        private readonly TcfStorage _storage;
        private readonly List<Action<MaxSdkBase.SdkConfiguration>> _waiting = new();
        private bool _subscribed;

        public MaxConsentProvider(TcfStorage storage) => _storage = storage;

        public string Name => PROVIDER_NAME;

        /// <summary>
        /// GDPR geography: Recorded when the form wrote a TCF string, Unknown when it has not - the
        /// state after a Reset - and privacy options offered either way. Elsewhere NotRequired. A MAX
        /// that did not initialize could ask nothing: Denied.
        /// </summary>
        public void RequestConsent(Action<ConsentStatus, bool> done) =>
            WhenInitialized(configuration =>
            {
                ConsentStatus status = Read(configuration);
                done(status, IsGdpr(configuration));
            });

        /// <summary>MAX's own CMP for a player who answered before; it resets the current answer itself and shows the form again.</summary>
        public void ShowPrivacyOptions(Action<ConsentStatus> done)
        {
            SynchronizationContext main = SynchronizationContext.Current;

            MaxSdk.CmpService.ShowCmpForExistingUser(error =>
            {
                if (error != null)
                    FlowLogger.LogWarning($"ShowPrivacyOptions - MAX's CMP answered {error.Code}: {error.Message}");

                Answer(main, () => done(Read(MaxSdk.GetSdkConfiguration())));
            });
        }

        public string ReadPurposeConsents() => _storage.ReadString("IABTCF_PurposeConsents");

        public string ReadCountryCode()
        {
            if (!MaxSdk.IsInitialized())
                return string.Empty;

            string country = MaxSdk.GetSdkConfiguration().CountryCode;
            return string.IsNullOrEmpty(country) ? string.Empty : country.ToUpperInvariant();
        }

        /// <summary>The ATT status MAX already asked for during its init; no second prompt. NotApplicable off iOS.</summary>
        public void RequestTracking(Action<TrackingStatus> done)
        {
            if (Application.platform != RuntimePlatform.IPhonePlayer)
            {
                done(TrackingStatus.NotApplicable);
                return;
            }

            WhenInitialized(configuration => done(ReadTracking(configuration)));
        }

        /// <summary>MAX has no consent reset of its own; the UMP inside its flow is reset, and the TCF keys removed.</summary>
        public void Reset()
        {
            _storage.ResetUmp();
            _storage.ClearKeys();
        }

        /// <summary>Drops the SDK-initialized subscription and whatever still waits on it; called when the plug's context is destroyed.</summary>
        public void Detach()
        {
            if (_subscribed)
                MaxSdkCallbacks.OnSdkInitializedEvent -= OnSdkInitialized;

            _subscribed = false;
            _waiting.Clear();
        }

        private ConsentStatus Read(MaxSdkBase.SdkConfiguration configuration)
        {
            if (configuration == null || !configuration.IsSuccessfullyInitialized)
            {
                FlowLogger.LogWarning("RequestConsent - MAX did not initialize, so its consent flow could not ask; consent counts as Denied.");
                return ConsentStatus.Denied;
            }

            bool hasTcfAnswer = _storage.ReadString("IABTCF_TCString").Length > 0;

            switch (configuration.ConsentFlowUserGeography)
            {
                case MaxSdkBase.ConsentFlowUserGeography.Gdpr:
                    return hasTcfAnswer ? ConsentStatus.Recorded : ConsentStatus.Unknown;
                case MaxSdkBase.ConsentFlowUserGeography.Other:
                    return ConsentStatus.NotRequired;
                default:
                    FlowLogger.LogWarning("RequestConsent - MAX reported no geography; is the Terms and Privacy Policy flow on in AppLovin's Integration Manager? The TCF string decides.");
                    return hasTcfAnswer ? ConsentStatus.Recorded : ConsentStatus.NotRequired;
            }
        }

        private static bool IsGdpr(MaxSdkBase.SdkConfiguration configuration) =>
            configuration != null && configuration.IsSuccessfullyInitialized
            && configuration.ConsentFlowUserGeography == MaxSdkBase.ConsentFlowUserGeography.Gdpr;

        private static TrackingStatus ReadTracking(MaxSdkBase.SdkConfiguration configuration)
        {
#if UNITY_IOS || UNITY_IPHONE || UNITY_EDITOR
            switch (configuration.AppTrackingStatus)
            {
                case MaxSdkBase.AppTrackingStatus.Authorized:
                    return TrackingStatus.Authorized;
                case MaxSdkBase.AppTrackingStatus.Denied:
                    return TrackingStatus.Denied;
                case MaxSdkBase.AppTrackingStatus.Restricted:
                    return TrackingStatus.Restricted;
                case MaxSdkBase.AppTrackingStatus.NotDetermined:
                    return TrackingStatus.NotDetermined;
                default:
                    return TrackingStatus.NotApplicable;
            }
#else
            return TrackingStatus.NotApplicable;
#endif
        }

        /// <summary>
        /// Runs the read once MAX is up: at once when it already is, otherwise on its SDK-initialized
        /// event. Past ten seconds a warning names the usual cause, and the wait goes on.
        /// </summary>
        private void WhenInitialized(Action<MaxSdkBase.SdkConfiguration> read)
        {
            if (MaxSdk.IsInitialized())
            {
                read(MaxSdk.GetSdkConfiguration());
                return;
            }

            SynchronizationContext main = SynchronizationContext.Current;
            _waiting.Add(configuration => Answer(main, () => read(configuration)));

            if (_subscribed)
                return;

            _subscribed = true;
            MaxSdkCallbacks.OnSdkInitializedEvent += OnSdkInitialized;
            WarnIfSlow(main);
        }

        private void OnSdkInitialized(MaxSdkBase.SdkConfiguration configuration)
        {
            MaxSdkCallbacks.OnSdkInitializedEvent -= OnSdkInitialized;
            _subscribed = false;

            var waiting = new List<Action<MaxSdkBase.SdkConfiguration>>(_waiting);
            _waiting.Clear();

            foreach (Action<MaxSdkBase.SdkConfiguration> read in waiting)
                read(configuration);
        }

        private void WarnIfSlow(SynchronizationContext main)
        {
            Task.Delay(SLOW_INIT_MILLISECONDS).ContinueWith(_ => Answer(main, () =>
            {
                if (!_subscribed)
                    return;

                FlowLogger.LogWarning("RequestConsent - MAX has not initialized after 10 seconds. The MAX plug waits for the Ads module to start MAX: file the shipped CD_Ads with InitializeOnLaunch on, not a copy that waits for consent - otherwise the two wait on each other.");
            }));
        }

        private static void Answer(SynchronizationContext main, Action answer)
        {
            if (main == null || SynchronizationContext.Current == main)
                answer();
            else
                main.Post(_ => answer(), null);
        }
    }
}
