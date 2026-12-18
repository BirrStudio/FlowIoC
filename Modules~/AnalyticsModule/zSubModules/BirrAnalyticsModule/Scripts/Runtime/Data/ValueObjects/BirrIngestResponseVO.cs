using System;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Data.ValueObjects
{
    /// <summary>
    /// What /ingest answers: <c>{accepted, rejected, detail, sample}</c>. The fields keep the JSON's
    /// lower-case names because JsonUtility matches them by name. A detail of 0 means the answer
    /// carried none, and the stored settings stay.
    /// </summary>
    [Serializable]
    public class BirrIngestResponseVO
    {
        public int accepted;
        public int rejected;
        public int detail;
        public double sample = -1;
    }
}
