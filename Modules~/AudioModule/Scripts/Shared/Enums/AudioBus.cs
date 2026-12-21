namespace Modules.AudioModule.Shared.Enums
{
    /// <summary>
    /// The levels a player turns on, off, up and down. Music is the Music channel. Sfx is the Sfx
    /// and Ui channels, and the Ambient channel too while the settings name no Ambient level.
    /// Ambient is the Ambient channel once they name one. Master is every channel: where the
    /// settings name a Master level, its switch and its level move the whole mix; where they name
    /// none, its switch only keeps new effects from starting, and music and what already plays go on.
    /// </summary>
    public enum AudioBus
    {
        Music = 0,
        Sfx = 1,
        Master = 2,
        Ambient = 3
    }
}
