using Modules.FirebaseInitModule.Enums;

namespace Modules.FirebaseInitModule.Data.ValueObjects
{
    /// <summary>One attempt's outcome, and Firebase's own words for it when it was not Available.</summary>
    internal class FirebaseCheckResultVO
    {
        public FirebaseCheckOutcome Outcome { get; }
        public string Reason { get; }

        public FirebaseCheckResultVO(FirebaseCheckOutcome outcome, string reason = "")
        {
            Outcome = outcome;
            Reason = reason ?? string.Empty;
        }
    }
}
