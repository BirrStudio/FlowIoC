using System;

namespace Modules.DeviceDebuggerModule.Enums
{
    /// <summary>
    /// Which of the panel's pages a game shows, as a set: a build handed to testers can keep the
    /// Options page alone, so the Signals page - every Incoming signal of every holder, each fired
    /// with one tap - is not in their hands. Choosing none reads as every page.
    /// </summary>
    [Flags]
    public enum DebugTabs
    {
        None = 0,
        Console = 1,
        Options = 2,
        Signals = 4,
        Stats = 8,
        Info = 16,
        All = Console | Options | Signals | Stats | Info
    }
}
