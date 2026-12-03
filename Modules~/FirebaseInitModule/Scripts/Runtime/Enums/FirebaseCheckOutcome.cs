namespace Modules.FirebaseInitModule.Enums
{
    /// <summary>What one attempt of the dependency check came back with.</summary>
    internal enum FirebaseCheckOutcome
    {
        Available = 0,
        // Firebase refused the call because another check was running; asking again helps.
        Refused = 1,
        // The check ran and Firebase cannot be used on this device.
        Unavailable = 2,
        // The Firebase SDK is not in the project.
        Missing = 3
    }
}
