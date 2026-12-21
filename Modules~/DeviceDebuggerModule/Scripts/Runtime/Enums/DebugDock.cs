namespace Modules.DeviceDebuggerModule.Enums
{
    /// <summary>
    /// Where the open panel stands. FullScreen covers the game, the way a phone wants it; Left and
    /// Right dock it to one edge, so a game on a wide screen plays on beside it.
    /// </summary>
    public enum DebugDock
    {
        FullScreen = 0,
        Left = 1,
        Right = 2
    }
}
