using Modules.AttributionModule.Data.ValueObjects;
using Modules.AttributionModule.Enums;

namespace Modules.AttributionModule.Services
{
    /// <summary>
    /// The module's one counterpart. Injecting this interface is the sanctioned cross-module
    /// reference: a game's Command calls TrackEvent where it decided the event happened. The steps
    /// a game binds instead of writing that Command sit under <see cref="Commands"/>, one file each
    /// beside this one. Plug and Unplug are for a provider's hosted context, never for a game's
    /// Command. Nothing is persisted: the game keeps its own counters and decides when an event fires.
    /// </summary>
    public partial interface IAttributionService
    {
        AttributionProviderState ProviderState { get; }

        string ProviderName { get; }

        /// <summary>ForgetDevice was called this session: nothing more is sent.</summary>
        bool IsForgotten { get; }

        /// <summary>Only needed when CD_Attribution.InitializeOnLaunch is off; bound after the game's consent step.</summary>
        void Initialize();

        /// <summary>Sent once the SDK is up, queued until then.</summary>
        void TrackEvent(string name);

        /// <summary>Sent like an event; skipped when CD_Attribution.TrackAdRevenue is off.</summary>
        void TrackAdRevenue(AttributionAdRevenueVO revenue);

        /// <summary>The US "do not sell or share" choice (false). Handed over before the SDK starts when set early.</summary>
        void SetThirdPartySharing(bool enabled);

        /// <summary>Google's DMA flags for an EEA player. Handed over before the SDK starts when set early.</summary>
        void SetGoogleDma(GoogleDmaVO dma);

        /// <summary>
        /// "Delete my data": the SDK forgets this device and stops for this install; queued events
        /// go and nothing more is sent this session. Works before Initialize too.
        /// </summary>
        void ForgetDevice();

        /// <summary>Called by a provider's hosted context in its Setup, never by a game's Command.</summary>
        void Plug(IAttributionProvider provider);

        void Unplug(IAttributionProvider provider);

        /// <summary>
        /// The steps a game binds in a sequence of its own, inside the interface so the one name a
        /// game knows is also where its steps are found. Each step is a file of its own,
        /// <c>IAttributionService.Commands.&lt;Step&gt;.cs</c>.
        /// </summary>
        public static partial class Commands
        {
        }
    }
}
