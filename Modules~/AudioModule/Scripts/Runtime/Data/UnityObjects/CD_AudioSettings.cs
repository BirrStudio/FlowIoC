using System.Collections.Generic;
using Modules.AudioModule.Data.ValueObjects;
using Modules.AudioModule.Shared.Enums;
using UnityEngine;
using UnityEngine.Audio;

namespace Modules.AudioModule.Data.UnityObjects
{
    /// <summary>
    /// How the module plays: the mixer, a group per channel, the voices each channel has, and
    /// the fade times. Filed in the Scriptables of AudioServiceRoot. The module ships one wired to
    /// Mixer_Audio; a game that wants its own files it on the Root in its scene instead of editing
    /// this one, so an update of the module never meets the game's settings.
    /// </summary>
    [CreateAssetMenu(fileName = "CD_AudioSettings", menuName = "FlowIoC/AudioModule/Data/CD_AudioSettings")]
    public class CD_AudioSettings : ScriptableObject
    {
        public AudioMixer Mixer;

        public AudioMixerGroup MusicGroup;
        public AudioMixerGroup SfxGroup;
        public AudioMixerGroup UiGroup;
        public AudioMixerGroup AmbientGroup;

        [Tooltip("The mixer's exposed parameter for the music level, in decibels.")]
        public string MusicVolumeParameter = "MusicVolume";

        [Tooltip("The mixer's exposed parameter for the sound effects level, in decibels.")]
        public string SfxVolumeParameter = "SfxVolume";

        [Tooltip("The mixer's exposed parameter for the master level, in decibels. Empty: the mixer has no master level, and the master switch only keeps new effects from starting; music and what already plays go on.")]
        public string MasterVolumeParameter = "";

        [Tooltip("The mixer's exposed parameter for the ambience level, in decibels. Empty: the Ambient channel follows the sound effects level.")]
        public string AmbientVolumeParameter = "";

        public List<AudioVoicesCVO> Voices = new()
        {
            new AudioVoicesCVO {Channel = AudioChannel.Sfx, Initial = 6, Max = 16},
            new AudioVoicesCVO {Channel = AudioChannel.Ui, Initial = 2, Max = 4},
            new AudioVoicesCVO {Channel = AudioChannel.Ambient, Initial = 1, Max = 4}
        };

        [Min(0f), Tooltip("Seconds one music track takes to hand over to the next.")]
        public float MusicCrossfade = 1f;

        [Min(0f), Tooltip("Seconds the mixer takes to move to a snapshot.")]
        public float SnapshotTransition = 0.5f;

        [Range(0f, 5f), Tooltip("How much a moving sound or listener bends the pitch (Unity's Doppler Level), given to every voice. 0 turns it off.")]
        public float DopplerLevel = 1f;

        [Min(0f), Tooltip("Seconds a sound takes to fade out when it is stopped by its key.")]
        public float StopFade = 0.25f;

        /// <summary>The exposed parameter a level writes to; empty when the mixer has none for it.</summary>
        public string ParameterOf(AudioBus bus) =>
            bus switch
            {
                AudioBus.Music => MusicVolumeParameter,
                AudioBus.Master => MasterVolumeParameter,
                AudioBus.Ambient => AmbientVolumeParameter,
                _ => SfxVolumeParameter
            };

        /// <summary>
        /// The level a channel follows besides Master. The Ambient channel follows a level of its own only where the mixer
        /// has one, and the sound effects level otherwise, as it always did.
        /// </summary>
        public AudioBus BusOf(AudioChannel channel) =>
            channel switch
            {
                AudioChannel.Music => AudioBus.Music,
                AudioChannel.Ambient when !string.IsNullOrEmpty(AmbientVolumeParameter) => AudioBus.Ambient,
                _ => AudioBus.Sfx
            };

        /// <summary>The voices a channel has; a channel the list leaves out gets the defaults.</summary>
        public AudioVoicesCVO VoicesFor(AudioChannel channel)
        {
            foreach (AudioVoicesCVO voices in Voices)
            {
                if (voices != null && voices.Channel == channel)
                    return voices;
            }

            return new AudioVoicesCVO {Channel = channel};
        }

        public AudioMixerGroup GroupOf(AudioChannel channel)
        {
            switch (channel)
            {
                case AudioChannel.Music: return MusicGroup;
                case AudioChannel.Ui: return UiGroup != null ? UiGroup : SfxGroup;
                case AudioChannel.Ambient: return AmbientGroup != null ? AmbientGroup : SfxGroup;
                default: return SfxGroup;
            }
        }
    }
}
