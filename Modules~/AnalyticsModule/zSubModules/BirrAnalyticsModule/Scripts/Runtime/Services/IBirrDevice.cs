using Modules.AnalyticsModule.BirrAnalyticsModule.Data.ValueObjects;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>What the plug reads off the device: the consent form's TCF answer, where the device is set, and what the app is.</summary>
    public interface IBirrDevice
    {
        /// <summary>Read afresh on every call: a privacy-options form may have changed it while the app was away.</summary>
        BirrTcfVO ReadTcf();

        /// <summary>The device's region, ISO 3166 two letters, upper case; empty when unknown.</summary>
        string Region { get; }

        /// <summary>The IANA time zone - "Europe/Berlin"; empty or a non-IANA name when unknown.</summary>
        string TimeZone { get; }

        string AppVersion { get; }

        /// <summary>"android", "ios", or the lower-case platform name elsewhere.</summary>
        string Platform { get; }
    }
}
