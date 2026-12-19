using System;
using System.Collections.Generic;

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
        public int LevelStarts;
        public int RvOffer;
        public int RvShow;
        public int RvReward;

        /// <summary>
        /// A level_start with no level end after it: what a session end reports as open_level. It
        /// outlives the session it started in, until the level's end event comes.
        /// </summary>
        public bool LevelOpen;
        public long OpenLevel;
        public long OpenLevelAttempt = -1;

        /// <summary>The session's foreground time when the open level started; its duration is the foreground time since.</summary>
        public long OpenLevelForegroundMs;

        /// <summary>The open level's foreground time in the sessions before this one.</summary>
        public long OpenLevelEarlierMs;

        /// <summary>Install ids "Delete my data" left behind, waiting for /ingest/delete to accept them.</summary>
        public List<string> PendingDeletions = new();

        public int RetryAttempt;
        public long NextRetryAtMs;
    }
}
