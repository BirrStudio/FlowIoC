using System;

namespace Modules.DeviceDebuggerModule.Enums
{
    /// <summary>
    /// The kinds of row the Console shows when it first opens - Errors alone, say, rather than
    /// thousands of plain lines. The kind buttons still change it on the device.
    /// </summary>
    [Flags]
    public enum DebugLogLevels
    {
        None = 0,
        Logs = 1,
        Warnings = 2,
        Errors = 4,
        All = Logs | Warnings | Errors
    }
}
