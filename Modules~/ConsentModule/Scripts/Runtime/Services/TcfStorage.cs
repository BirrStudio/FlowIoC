using System;
using FlowIoC.ConsoleModule;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine;
#endif

namespace Modules.ConsentModule.Services
{
    /// <summary>
    /// Where a TCF consent form keeps its answer on the device, for the plugs that read it back or
    /// forget it: on Android the app's default SharedPreferences (<c>&lt;package&gt;_preferences</c>),
    /// on iOS <c>NSUserDefaults.standardUserDefaults</c> - not Unity's PlayerPrefs, which is another
    /// file on Android, so <c>PlayerPrefs.DeleteAll</c> never clears it. In the Editor there is
    /// nothing stored, so every call answers empty.
    /// </summary>
    public class TcfStorage
    {
        private const string TCF_PREFIX = "IABTCF_";
        private const string GPP_PREFIX = "IABGPP_";

        /// <summary>A string the form wrote - <c>IABTCF_PurposeConsents</c>, <c>IABTCF_TCString</c> - or empty.</summary>
        public string ReadString(string key)
        {
            try
            {
                return ReadNative(key) ?? string.Empty;
            }
            catch (Exception exception)
            {
                FlowLogger.LogWarning($"TcfStorage - could not read {key}: {exception.Message}");
                return string.Empty;
            }
        }

        /// <summary>
        /// Asks Google UMP to forget its consent state, when UMP is in the build (MAX's consent flow
        /// adds it). Google documents the call for testing; it is the one call that makes UMP ask
        /// again like a first install, which is what "Delete my data" needs.
        /// </summary>
        public void ResetUmp()
        {
            try
            {
                ResetUmpNative();
            }
            catch (Exception exception)
            {
                FlowLogger.LogWarning($"TcfStorage - UMP could not be reset: {exception.Message}");
            }
        }

        /// <summary>Removes every IABTCF_ and IABGPP_ key, so no SDK reads the old answer before the form runs again.</summary>
        public void ClearKeys()
        {
            try
            {
                int removed = ClearKeysNative();
                FlowLogger.Log($"TcfStorage - {removed} IABTCF_/IABGPP_ key(s) removed.");
            }
            catch (Exception exception)
            {
                FlowLogger.LogWarning($"TcfStorage - the TCF keys could not be removed: {exception.Message}");
            }
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private string ReadNative(string key)
        {
            using (AndroidJavaObject preferences = Preferences())
                return preferences.Call<string>("getString", key, string.Empty);
        }

        private void ResetUmpNative()
        {
            using (AndroidJavaObject activity = Activity())
            using (var platform = new AndroidJavaClass("com.google.android.ump.UserMessagingPlatform"))
            using (AndroidJavaObject information = platform.CallStatic<AndroidJavaObject>("getConsentInformation", activity))
                information.Call("reset");
        }

        private int ClearKeysNative()
        {
            int removed = 0;

            using (AndroidJavaObject preferences = Preferences())
            using (AndroidJavaObject all = preferences.Call<AndroidJavaObject>("getAll"))
            using (AndroidJavaObject keys = all.Call<AndroidJavaObject>("keySet"))
            using (AndroidJavaObject iterator = keys.Call<AndroidJavaObject>("iterator"))
            using (AndroidJavaObject editor = preferences.Call<AndroidJavaObject>("edit"))
            {
                while (iterator.Call<bool>("hasNext"))
                {
                    string key;

                    using (AndroidJavaObject next = iterator.Call<AndroidJavaObject>("next"))
                        key = next.Call<string>("toString");

                    if (!key.StartsWith(TCF_PREFIX, StringComparison.Ordinal) && !key.StartsWith(GPP_PREFIX, StringComparison.Ordinal))
                        continue;

                    editor.Call<AndroidJavaObject>("remove", key).Dispose();
                    removed++;
                }

                editor.Call<bool>("commit");
            }

            return removed;
        }

        private static AndroidJavaObject Activity()
        {
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                return player.GetStatic<AndroidJavaObject>("currentActivity");
        }

        /// <summary>The file PreferenceManager.getDefaultSharedPreferences opens: &lt;package&gt;_preferences, private.</summary>
        private static AndroidJavaObject Preferences()
        {
            using (AndroidJavaObject activity = Activity())
            {
                string name = activity.Call<string>("getPackageName") + "_preferences";
                return activity.Call<AndroidJavaObject>("getSharedPreferences", name, 0);
            }
        }
#elif UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern string FlowIoC_TcfStorage_ReadString(string key);
        [DllImport("__Internal")] private static extern bool FlowIoC_TcfStorage_ResetUmp();
        [DllImport("__Internal")] private static extern int FlowIoC_TcfStorage_ClearKeys();

        private string ReadNative(string key) => FlowIoC_TcfStorage_ReadString(key);

        private void ResetUmpNative()
        {
            if (!FlowIoC_TcfStorage_ResetUmp())
                FlowLogger.Log("TcfStorage - UMP is not in this build; nothing to reset there.");
        }

        private int ClearKeysNative() => FlowIoC_TcfStorage_ClearKeys();
#else
        private string ReadNative(string key) => string.Empty;

        private void ResetUmpNative() => FlowLogger.Log("TcfStorage - the Editor stores no UMP state; nothing to reset.");

        private int ClearKeysNative() => 0;
#endif
    }
}
