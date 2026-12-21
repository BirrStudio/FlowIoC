using System.Collections.Generic;
using Modules.AudioModule.Entities;
using Modules.AudioModule.Shared;
using Modules.AudioModule.Shared.Enums;

namespace Modules.AudioModule.Models
{
    internal interface IAudioVoiceModel
    {
        void Add(AudioVoice voice);

        /// <summary>The voice a handle names while it still plays that sound; null once it plays another, or never did.</summary>
        AudioVoice Find(AudioHandle handle);

        IReadOnlyList<AudioVoice> VoicesOf(AudioChannel channel);

        IEnumerable<AudioVoice> All { get; }

        /// <summary>A voice of the channel that is playing nothing, or null.</summary>
        AudioVoice FindIdle(AudioChannel channel);

        /// <summary>The channel's voice that started first, or null for a channel with none.</summary>
        AudioVoice FindOldest(AudioChannel channel);

        /// <summary>How many of the channel's voices play this key, not counting one fading out to stop.</summary>
        int CountPlaying(AudioChannel channel, AudioKey key);

        /// <summary>Of the channel's voices that play this key, the one that started first; null for none.</summary>
        AudioVoice FindOldestPlaying(AudioChannel channel, AudioKey key);

        /// <summary>
        /// The channel's least important busy voice - the highest Priority number; among equals one fading out to stop,
        /// then the oldest - or null for a channel with none busy.
        /// </summary>
        AudioVoice FindLeastImportant(AudioChannel channel);

        /// <summary>The two music voices a crossfade moves between.</summary>
        void SetMusicVoices(AudioVoice first, AudioVoice second);

        /// <summary>The music voice playing now, or null while no music plays.</summary>
        AudioVoice CurrentMusic { get; }

        /// <summary>The music voice the next track starts on.</summary>
        AudioVoice NextMusic { get; }

        /// <summary>Makes the next voice current - the crossfade handed over.</summary>
        void SwapMusic();

        void ClearMusic();
    }
}
