using System;
using System.Collections.Generic;
using Firebase.Analytics;
using FlowIoC.ConsoleModule;
using Modules.AnalyticsModule.Data.ValueObjects;
using Modules.AnalyticsModule.Enums;
using Modules.AnalyticsModule.Services;
using Modules.FirebaseInitModule.Services;

namespace Modules.AnalyticsModule.FirebaseAnalyticsModule.Services
{
    /// <summary>
    /// Firebase Analytics behind the socket. The bring-up is FirebaseInitModule's one dependency
    /// check; every event is cut to Firebase's limits first and the cut is reported,
    /// so a name the SDK would silently reject is fixed by the developer instead. Consent is
    /// Google Consent Mode's four flags, one to one. In the Editor the SDK's desktop stub answers.
    /// </summary>
    public class FirebaseAnalyticsProvider : IAnalyticsProvider
    {
        private readonly IFirebaseInitService _firebase;
        private readonly AnalyticsEventTrimmer _trimmer = new();
        private readonly AnalyticsLimitsVO _limits = new(40, 40, 100, 25);

        public FirebaseAnalyticsProvider(IFirebaseInitService firebase) => _firebase = firebase;

        public string Name => "Firebase";

        // Firebase is checked once for the app, by FirebaseInitModule: a check of the plug's own
        // would run beside Remote Config's and a game's Crashlytics gate, and Firebase refuses a
        // check while another runs. The queue in the core holds the events until this answers.
        public void Initialize(Action<bool> ready) => _firebase.WhenReady(available =>
        {
            if (available)
                FlowLogger.Log("Initialize - Firebase is available.");

            ready(available);
        });

        public void Log(AnalyticsEventVO analyticsEvent)
        {
            AnalyticsEventVO trimmed = _trimmer.Trim(analyticsEvent, _limits, out string report);

            if (report.Length > 0)
                FlowLogger.LogWarning($"Log - '{analyticsEvent.Name}' cut for Firebase: {report}");

            if (trimmed.Parameters.Count == 0)
            {
                FirebaseAnalytics.LogEvent(trimmed.Name);
                return;
            }

            var parameters = new Parameter[trimmed.Parameters.Count];

            for (int i = 0; i < parameters.Length; i++)
                parameters[i] = ToParameter(trimmed.Parameters[i]);

            FirebaseAnalytics.LogEvent(trimmed.Name, parameters);
        }

        public void SetUserProperty(string name, string value) => FirebaseAnalytics.SetUserProperty(name, value);

        public void SetUserId(string userId) => FirebaseAnalytics.SetUserId(userId);

        /// <summary>
        /// The consent, then collection switched on. A game that waits for consent ships
        /// firebase_analytics_collection_enabled=false (AndroidManifest) and
        /// FIREBASE_ANALYTICS_COLLECTION_ENABLED=NO (Info.plist), so Firebase's own events wait too;
        /// collection starts here, once consent is in. Firebase keeps both across launches.
        /// Without those two entries collection is already on and the call changes nothing.
        /// </summary>
        public void SetConsent(AnalyticsConsentVO consent)
        {
            FirebaseAnalytics.SetConsent(new Dictionary<ConsentType, ConsentStatus>
            {
                {ConsentType.AnalyticsStorage, Status(consent.AnalyticsStorage)},
                {ConsentType.AdStorage, Status(consent.AdStorage)},
                {ConsentType.AdUserData, Status(consent.AdUserData)},
                {ConsentType.AdPersonalization, Status(consent.AdPersonalization)}
            });

            FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
        }

        /// <summary>
        /// Clears the analytics data on the device and resets the app instance id; what Firebase's
        /// servers hold stays. Firebase keeps the consent and the collection switch across launches,
        /// so both go back too - every consent type denied, collection off - or the next launch would
        /// collect on the old answer before the player has been asked again. The next SetConsent
        /// switches collection on.
        /// </summary>
        public void ResetData()
        {
            FirebaseAnalytics.ResetAnalyticsData();
            FirebaseAnalytics.SetConsent(new Dictionary<ConsentType, ConsentStatus>
            {
                {ConsentType.AnalyticsStorage, ConsentStatus.Denied},
                {ConsentType.AdStorage, ConsentStatus.Denied},
                {ConsentType.AdUserData, ConsentStatus.Denied},
                {ConsentType.AdPersonalization, ConsentStatus.Denied}
            });
            FirebaseAnalytics.SetAnalyticsCollectionEnabled(false);
        }

        private Parameter ToParameter(AnalyticsParameterVO parameter) => parameter.Kind switch
        {
            AnalyticsParameterKind.Long => new Parameter(parameter.Name, parameter.LongValue),
            AnalyticsParameterKind.Double => new Parameter(parameter.Name, parameter.DoubleValue),
            AnalyticsParameterKind.Bool => new Parameter(parameter.Name, parameter.BoolValue ? 1L : 0L),
            _ => new Parameter(parameter.Name, parameter.StringValue ?? string.Empty)
        };

        private ConsentStatus Status(bool granted) => granted ? ConsentStatus.Granted : ConsentStatus.Denied;
    }
}
