using System;
using System.Globalization;
using FlowIoC.ConsoleModule;
using Modules.AnalyticsModule.BirrAnalyticsModule.Data.ValueObjects;
using UnityEngine;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>
    /// The device as Unity sees it. The TCF keys are where a consent form writes them - on Android
    /// the app's default SharedPreferences (<c>&lt;package&gt;_preferences</c>, not PlayerPrefs' file),
    /// on iOS <c>NSUserDefaults.standardUserDefaults</c>, which is where PlayerPrefs reads on iOS.
    /// In the Editor nothing is stored, so the TCF answer is absent.
    /// </summary>
    public class UnityBirrDevice : IBirrDevice
    {
        private const string GDPR_APPLIES = "IABTCF_gdprApplies";
        private const string PURPOSE_CONSENTS = "IABTCF_PurposeConsents";

        public BirrTcfVO ReadTcf()
        {
            try
            {
                return ReadTcfNative();
            }
            catch (Exception exception)
            {
                FlowLogger.LogWarning($"ReadTcf - the TCF keys could not be read: {exception.Message}");
                return new BirrTcfVO(-1, string.Empty);
            }
        }

        public string Region
        {
            get
            {
                try
                {
                    string region = RegionNative();

                    if (string.IsNullOrEmpty(region))
                        region = new RegionInfo(CultureInfo.CurrentCulture.Name).TwoLetterISORegionName;

                    return region.Length == 2 ? region.ToUpperInvariant() : string.Empty;
                }
                catch (Exception)
                {
                    return string.Empty;
                }
            }
        }

        public string TimeZone
        {
            get
            {
                try
                {
                    return TimeZoneInfo.Local.Id ?? string.Empty;
                }
                catch (Exception)
                {
                    return string.Empty;
                }
            }
        }

        public string AppVersion => Application.version;

        public string Platform => Application.platform switch
        {
            RuntimePlatform.Android => "android",
            RuntimePlatform.IPhonePlayer => "ios",
            _ => Application.platform.ToString().ToLowerInvariant()
        };

#if UNITY_ANDROID && !UNITY_EDITOR
        private BirrTcfVO ReadTcfNative()
        {
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            using (AndroidJavaObject preferences = activity.Call<AndroidJavaObject>("getSharedPreferences",
                       activity.Call<string>("getPackageName") + "_preferences", 0))
            using (AndroidJavaObject all = preferences.Call<AndroidJavaObject>("getAll"))
            {
                // A form may store gdprApplies as an int or as a string; the map's value reads either.
                string applies = ValueText(all, GDPR_APPLIES);
                return new BirrTcfVO(int.TryParse(applies, out int value) ? value : -1, ValueText(all, PURPOSE_CONSENTS));
            }
        }

        private string ValueText(AndroidJavaObject map, string key)
        {
            using (AndroidJavaObject value = map.Call<AndroidJavaObject>("get", key))
                return value == null ? string.Empty : value.Call<string>("toString");
        }

        private string RegionNative()
        {
            using (var locale = new AndroidJavaClass("java.util.Locale"))
            using (AndroidJavaObject current = locale.CallStatic<AndroidJavaObject>("getDefault"))
                return current.Call<string>("getCountry");
        }
#elif UNITY_IOS && !UNITY_EDITOR
        private BirrTcfVO ReadTcfNative()
        {
            int applies = PlayerPrefs.HasKey(GDPR_APPLIES) ? PlayerPrefs.GetInt(GDPR_APPLIES, -1) : -1;
            return new BirrTcfVO(applies, PlayerPrefs.GetString(PURPOSE_CONSENTS, string.Empty));
        }

        private string RegionNative() => string.Empty;
#else
        private BirrTcfVO ReadTcfNative() => new(-1, string.Empty);

        private string RegionNative() => string.Empty;
#endif
    }
}
