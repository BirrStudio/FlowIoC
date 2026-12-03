namespace Modules.CrashReportingModule.Enums
{
    /// <summary>Where the provider is: reports queue while Starting, go out once Ready, are dropped once Failed.</summary>
    internal enum CrashReportingState
    {
        Starting = 0,
        Ready = 1,
        Failed = 2
    }
}
