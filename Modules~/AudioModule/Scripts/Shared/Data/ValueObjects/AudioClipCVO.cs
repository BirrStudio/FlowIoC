using System;
using System.Collections.Generic;
using Modules.AudioModule.Shared.Enums;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Modules.AudioModule.Shared.Data.ValueObjects
{
    /// <summary>
    /// One sound in a bank: the key it answers to, the clips it picks from, and how it plays.
    /// How loud, where and whether it is 3D are said here once, not at every place that plays it.
    /// </summary>
    [Serializable]
    public class AudioClipCVO
    {
        [AudioKeyId]
        public string Key;

        [Tooltip("One clip, or several variants: a play picks one at random and never the same one twice in a row.")]
        public List<AssetReferenceT<AudioClip>> Clips = new();

        [Range(0f, 1f)]
        public float Volume = 1f;

        public AudioChannel Channel = AudioChannel.Sfx;

        public bool Loop;

        [Range(0f, 1f), Tooltip("0 plays flat wherever it is played; 1 plays from the point PlayAt names.")]
        public float SpatialBlend;

        [Min(0f), Tooltip("Within this distance a 3D sound plays at full volume.")]
        public float MinDistance = 1f;

        [Min(0f), Tooltip("Beyond this distance a 3D sound is no longer heard.")]
        public float MaxDistance = 30f;

        [Min(0f), Tooltip("Seconds that must pass before this sound plays again. A play inside the gap is dropped.")]
        public float MinInterval;

        [Range(0, 256), Tooltip("How much this sound matters when voices run short: 0 the most, 256 the least. A channel that steals by priority stops its least important sound for a more important one, and Unity's own voice limit drops the least important first.")]
        public int Priority = 128;

        [Min(0), Tooltip("The most copies of this sound that play at once; 0 sets no limit. A one-shot past it takes the voice of its oldest copy. A loop past it is not started, and the copy playing goes on.")]
        public int MaxInstances;

        [Range(0f, 12f), Tooltip("Semitones each play's pitch may move up or down at random, so a sound played often does not repeat itself. 0 keeps the clip's own pitch.")]
        public float PitchSpread;

        [Tooltip("How a 3D sound fades between Min Distance and Max Distance. Linear reaches silence at Max Distance; Logarithmic is Unity's default and never quite does.")]
        public AudioRolloffMode Rolloff = AudioRolloffMode.Logarithmic;

        [Tooltip("A loop starts at a random point of its clip, so copies started together - three torches lit at once - do not play in step and sound as one. Off: every copy starts at the clip's beginning. Music always starts at its beginning.")]
        public bool RandomStart;
    }
}
