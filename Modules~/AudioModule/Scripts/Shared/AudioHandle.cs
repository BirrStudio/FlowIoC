using System;

namespace Modules.AudioModule.Shared
{
    /// <summary>
    /// One copy of a sound, as IAudioService.PlayAttached answers it: the voice that plays it, and which of that voice's
    /// sounds it is, so a handle kept after its sound has ended stops nothing once the voice plays another. The empty handle
    /// names no copy: the sound did not start.
    /// </summary>
    public readonly struct AudioHandle : IEquatable<AudioHandle>
    {
        public AudioHandle(int voice, int generation)
        {
            Voice = voice;
            Generation = generation;
        }

        /// <summary>The voice's number among the module's effect voices.</summary>
        public int Voice { get; }

        /// <summary>Which of the voice's sounds: the voice counts them from 1 as it plays them.</summary>
        public int Generation { get; }

        public bool IsEmpty => Generation == 0;

        public bool Equals(AudioHandle other) => Voice == other.Voice && Generation == other.Generation;

        public override bool Equals(object obj) => obj is AudioHandle other && Equals(other);

        public override int GetHashCode() => (Voice * 397) ^ Generation;

        public override string ToString() => IsEmpty ? "(no sound)" : $"voice {Voice}, sound {Generation}";
    }
}
