using System;
using Modules.AttributionModule.Data.ValueObjects;

namespace Modules.AttributionModule.Services
{
    /// <summary>
    /// One attribution SDK behind the service - Adjust, or your own. A provider is plugged by its
    /// own hosted context and is asked to initialize once the service launches (or when the game
    /// says so). The privacy calls may come before Initialize, and the provider hands them to its
    /// SDK then - Adjust applies them at start. Events and revenue come only once it reported ready.
    /// It never decides whether something is sent; it sends what it is given.
    /// </summary>
    public interface IAttributionProvider
    {
        /// <summary>The name the console and the model show - "Adjust", "Mock".</summary>
        string Name { get; }

        /// <summary>Starts the SDK and reports once, on the main thread, whether it is usable.</summary>
        void Initialize(Action<bool> ready);

        /// <summary>The game's event name; the provider maps it to its SDK's own identifier.</summary>
        void TrackEvent(string name);

        void TrackAdRevenue(AttributionAdRevenueVO revenue);

        /// <summary>False: the player chose "do not sell or share"; the SDK stops sharing with partners.</summary>
        void SetThirdPartySharing(bool enabled);

        /// <summary>Google's Digital Markets Act flags, for players in the EEA.</summary>
        void SetGoogleDma(GoogleDmaVO dma);

        /// <summary>"Delete my data": the SDK asks its backend to forget this device and stops for this install.</summary>
        void ForgetDevice();
    }
}
