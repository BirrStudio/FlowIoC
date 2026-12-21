using Modules.AudioModule.Shared.Enums;

namespace Modules.AudioModule.Constants
{
    internal static class AudioConstants
    {
        /// <summary>Where under a module's Resources its bank sits: Resources/Audio/CD_AudioBank.asset.</summary>
        public const string BANK_RESOURCES_FOLDER = "Audio";

        public const string PREFS_MUSIC_ENABLED = "flowioc.audio.music.enabled";
        public const string PREFS_MUSIC_VOLUME = "flowioc.audio.music.volume";
        public const string PREFS_SFX_ENABLED = "flowioc.audio.sfx.enabled";
        public const string PREFS_SFX_VOLUME = "flowioc.audio.sfx.volume";
        public const string PREFS_MASTER_ENABLED = "flowioc.audio.master.enabled";
        public const string PREFS_MASTER_VOLUME = "flowioc.audio.master.volume";
        public const string PREFS_AMBIENT_ENABLED = "flowioc.audio.ambient.enabled";
        public const string PREFS_AMBIENT_VOLUME = "flowioc.audio.ambient.volume";

        /// <summary>The level an exposed volume takes for silence; the mixer's own floor.</summary>
        public const float SILENT_DECIBELS = -80f;

        /// <summary>Where a level's on-or-off choice is stored.</summary>
        public static string EnabledKeyOf(AudioBus bus) =>
            bus switch
            {
                AudioBus.Music => PREFS_MUSIC_ENABLED,
                AudioBus.Master => PREFS_MASTER_ENABLED,
                AudioBus.Ambient => PREFS_AMBIENT_ENABLED,
                _ => PREFS_SFX_ENABLED
            };

        /// <summary>Where a level's volume, 0 to 1, is stored.</summary>
        public static string VolumeKeyOf(AudioBus bus) =>
            bus switch
            {
                AudioBus.Music => PREFS_MUSIC_VOLUME,
                AudioBus.Master => PREFS_MASTER_VOLUME,
                AudioBus.Ambient => PREFS_AMBIENT_VOLUME,
                _ => PREFS_SFX_VOLUME
            };
    }
}
