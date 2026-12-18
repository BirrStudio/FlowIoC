using System;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Data.ValueObjects
{
    /// <summary>
    /// Everything the plug remembers between launches but the queue: the identity, the server's
    /// detail settings, the last consent answer the game handed over, the open session and the
    /// retry clock. An empty InstallId means none exists - first launch, or Aggregate mode.
    /// </summary>
    [Serializable]
    public class BirrStateSVO
    {
        public string InstallId = string.Empty;
        public string InstallDate = string.Empty;
        public string LastEventDay = string.Empty;

        public int Detail = 1;
        public double Sample = 1;

        public bool HasGoogleConsent;
        public bool GoogleAnalyticsStorage;

        public long SessionNumber;
        public bool SessionOpen;
        public bool SessionStartSent;
        public long ForegroundSinceMs;
        public long ForegroundMs;
        public long BackgroundSinceMs;
        public long LastActiveMs;
        public int LevelsPlayed;
        public int RvOffer;
        public int RvShow;
        public int RvReward;

        public int RetryAttempt;
        public long NextRetryAtMs;
    }
}
