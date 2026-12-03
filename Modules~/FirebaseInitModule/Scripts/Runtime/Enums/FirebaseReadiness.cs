namespace Modules.FirebaseInitModule.Enums
{
    /// <summary>Where Firebase's one dependency check stands.</summary>
    public enum FirebaseReadiness
    {
        Unknown = 0,
        Checking = 1,
        Available = 2,
        Unavailable = 3
    }
}
