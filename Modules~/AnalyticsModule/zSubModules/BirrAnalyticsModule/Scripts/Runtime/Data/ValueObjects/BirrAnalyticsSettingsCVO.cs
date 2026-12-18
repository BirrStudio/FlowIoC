using System;
using UnityEngine;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Data.ValueObjects
{
    /// <summary>
    /// What CD_BirrAnalytics carries. Game and Key are the game's; every other value is the
    /// contract's default (Birr Projects docs/analytics.md, section 1) and changes only with it.
    /// </summary>
    [Serializable]
    public class BirrAnalyticsSettingsCVO
    {
        [Tooltip("The game's slug on Birr Projects - \"jumping-rabbits\".")]
        public string Game = string.Empty;

        [Tooltip("The game's ingest key from Birr Projects.")]
        public string Key = string.Empty;

        [Tooltip("The ingest server; the batches go to <BaseUrl>/api/ingest and \"Delete my data\" to <BaseUrl>/api/ingest/delete.")]
        public string BaseUrl = "https://ingest.birrstudio.com";

        [Tooltip("Post from the Editor too. Off: the Editor logs each batch it would send and treats it as accepted, so a test session never reaches the game's numbers.")]
        public bool SendFromEditor;

        [Tooltip("Seconds in the background that still keep the same session.")]
        public int BackgroundGraceSeconds = 30;

        [Tooltip("Queued events that start a send at detail level 1.")]
        public int BatchSizeDetail1 = 50;

        [Tooltip("Queued events that start a send at detail level 2.")]
        public int BatchSizeDetail2 = 200;

        [Tooltip("Most events in one request.")]
        public int MaxEventsPerRequest = 200;

        [Tooltip("Most bytes in one request body.")]
        public int MaxBytesPerRequest = 64 * 1024;

        [Tooltip("Most events kept on the device; past it the oldest is dropped.")]
        public int QueueMaxEvents = 5000;

        [Tooltip("Days an event waits on the device before it is dropped.")]
        public int QueueMaxAgeDays = 7;

        [Tooltip("Seconds before the first retry; each failure after it doubles the wait.")]
        public int RetryFirstSeconds = 10;

        [Tooltip("The longest wait between retries, in seconds.")]
        public int RetryMaxSeconds = 900;

        [Tooltip("Seconds a request may take before it counts as a network error.")]
        public int RequestTimeoutSeconds = 20;

        [Tooltip("Longest string value - a placement, a network, a product, a booster id - before it is cut.")]
        public int StringValueLength = 64;
    }
}
