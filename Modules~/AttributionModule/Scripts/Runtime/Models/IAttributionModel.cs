using Modules.AttributionModule.Data.ValueObjects;
using Modules.AttributionModule.Enums;
using Modules.AttributionModule.Services;

namespace Modules.AttributionModule.Models
{
    /// <summary>
    /// The plugged provider and where it is, the privacy choices as current values - handed to a
    /// provider before it starts, and at once to one already up - and the sends waiting for it. No
    /// decisions; the commands take them.
    /// </summary>
    public interface IAttributionModel
    {
        const int PENDING_CAP = 200;

        AttributionSettingsCVO Settings { get; }

        IAttributionProvider Provider { get; }

        AttributionProviderState ProviderState { get; }

        bool IsInitializeRequested { get; }

        bool? ThirdPartySharing { get; }

        GoogleDmaVO? GoogleDma { get; }

        bool IsForgotten { get; }

        int PendingCount { get; }

        void Plug(IAttributionProvider provider);

        void Unplug();

        void SetProviderState(AttributionProviderState state);

        void RequestInitialize();

        void SetThirdPartySharing(bool enabled);

        void SetGoogleDma(GoogleDmaVO dma);

        void MarkForgotten();

        /// <summary>Queues the send; true when the cap pushed the oldest one out to make room.</summary>
        bool Enqueue(PendingAttributionVO pending);

        bool TryDequeue(out PendingAttributionVO pending);

        /// <summary>Empties the queue and says how many it held, the cap's drops included.</summary>
        int ClearPending();

        /// <summary>Reads how many the cap pushed out since the last read, and resets it.</summary>
        int TakeDropped();
    }
}
