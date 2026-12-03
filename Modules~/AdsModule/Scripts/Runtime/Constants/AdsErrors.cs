namespace Modules.AdsModule.Constants
{
    /// <summary>Load failure reasons the module itself acts on; any other reason is the SDK's own text.</summary>
    public static class AdsErrors
    {
        /// <summary>
        /// The plug has no ad unit id for this platform - a banner on iOS before the id exists. A
        /// load failing for this reason is not retried: no wait would make an id appear.
        /// </summary>
        public const string NoAdUnitId = "no ad unit id";
    }
}
