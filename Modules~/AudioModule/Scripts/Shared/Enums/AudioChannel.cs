namespace Modules.AudioModule.Shared.Enums
{
    /// <summary>
    /// Where a sound plays: a mixer group, and a set of voices of its own with its own limit.
    /// Music follows the player's music setting, Sfx and Ui the sound setting. Ambient follows the Ambient level where
    /// CD_AudioSettings names one, the sound setting where it does not (CD_AudioSettings.BusOf). Master is over all four.
    /// </summary>
    public enum AudioChannel
    {
        Music = 0,
        Sfx = 1,
        Ui = 2,
        Ambient = 3
    }
}
