using System.Text;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>
    /// Whether an install is in the sample: <c>hash(install_id) mod 10000 &lt; sample × 10000</c>, the
    /// hash FNV-1a over the id's UTF-8 bytes, so the same install stays on the same side.
    /// </summary>
    public class BirrSampler
    {
        public bool IsSampled(string installId, double sample)
        {
            if (sample >= 1)
                return true;

            if (sample <= 0 || string.IsNullOrEmpty(installId))
                return false;

            return Bucket(installId) < sample * 10000;
        }

        public uint Bucket(string installId)
        {
            uint hash = 2166136261;

            foreach (byte b in Encoding.UTF8.GetBytes(installId))
            {
                hash ^= b;
                hash *= 16777619;
            }

            return hash % 10000;
        }
    }
}
