using System.Collections.Generic;
using FlowIoC.BaseModule.Function.Provider;
using FlowIoC.BaseModule.Function.ReturnableFunctions;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AudioModule.Data.ValueObjects;
using Modules.AudioModule.Entities;
using Modules.AudioModule.Enums;
using Modules.AudioModule.Models;
using Modules.AudioModule.Shared;
using Modules.AudioModule.Shared.Data.ValueObjects;
using Modules.AudioModule.Shared.Enums;
using UnityEngine;

namespace Modules.AudioModule.Controllers
{
    /// <summary>
    /// Every decision one sound effect involves, shared by Play and PlayAt: the key known and its
    /// bank loaded, the sound off or still inside its interval, its copies at their limit, a
    /// variant, a pitch, and a voice - idle, newly made under the channel's limit, or taken by the
    /// channel's steal when it is full. Answers the voice that started it, null when it did not start.
    /// </summary>
    internal class StartSoundFunction : FunctionReturn<AudioVoice, AudioKey, bool, Vector3>
    {
        [Inject] private IAudioSettingsModel _settings { get; set; }
        [Inject] private IAudioBankModel _banks { get; set; }
        [Inject] private IAudioVoiceModel _voices { get; set; }
        [Inject] private IFunctionProvider _functions { get; set; }

        public override AudioVoice Execute(AudioKey key, bool atPosition, Vector3 position)
        {
            if (!_banks.TryGetSound(key, out AudioClipCVO sound))
            {
                FlowLogger.LogWarning($"Play - no bank has a sound for {key}. Add a row for it to the bank of the module that declares it.");
                return null;
            }

            if (sound.Channel == AudioChannel.Music)
            {
                FlowLogger.LogWarning($"Play - {key} is on the Music channel. Music plays through IAudioService.Commands.PlayMusic.");
                return null;
            }

            if (!_settings.IsEnabled(AudioBus.Master) || !_settings.IsEnabled(_settings.Settings.BusOf(sound.Channel)))
                return null;

            if (_banks.StateOf(key.Bank) != AudioBankState.Loaded)
            {
                FlowLogger.LogWarning($"Play - {key} was asked for before the {key.Bank} bank was loaded. Tick Preload At Boot on the bank, or bind IAudioService.Commands.LoadBank before this step.");
                return null;
            }

            IReadOnlyList<AudioClip> clips = _banks.ClipsOf(key);

            if (clips.Count == 0)
            {
                FlowLogger.LogWarning($"Play - {key} has no clip that loaded. Give its row a clip in the {key.Bank} bank.");
                return null;
            }

            float now = Time.unscaledTime;

            if (_banks.IsCoolingDown(key, now, sound.MinInterval))
                return null;

            AudioVoice voice;

            if (sound.MaxInstances > 0 && _voices.CountPlaying(sound.Channel, key) >= sound.MaxInstances)
            {
                // A loop already playing goes on as it is; a one-shot takes the voice of its oldest copy.
                if (sound.Loop)
                    return null;

                voice = _voices.FindOldestPlaying(sound.Channel, key);
                voice?.Stop();
            }
            else
            {
                voice = TakeVoice(sound.Channel, sound.Priority, sound.Loop);
            }

            if (voice == null)
            {
                FlowLogger.Log($"Play - {key} dropped: every {sound.Channel} voice is playing and the channel keeps them.");
                return null;
            }

            AudioClip clip = clips[_banks.PickVariant(key, clips.Count)];
            float pitch = sound.PitchSpread > 0f ? Mathf.Pow(2f, _banks.NextPitchOffset(sound.PitchSpread) / 12f) : 1f;
            // A loop that asks for it starts anywhere in its clip, so copies started together - three torches lit at once -
            // do not play in step and sound as one.
            float startTime = sound.Loop && sound.RandomStart ? _banks.NextStartTime(clip) : 0f;

            // A source that is off - the Root going away - plays nothing: no copy, no handle, no interval spent.
            if (!voice.Play(key, clip, sound, atPosition ? position : _settings.Root.position, sound.Volume, pitch, startTime))
                return null;

            _banks.MarkPlayed(key, now);
            return voice;
        }

        private AudioVoice TakeVoice(AudioChannel channel, int priority, bool loop)
        {
            AudioVoice idle = _voices.FindIdle(channel);

            if (idle != null)
                return idle;

            AudioVoicesCVO limits = _settings.Settings.VoicesFor(channel);

            if (_voices.VoicesOf(channel).Count < limits.Max)
                return _functions.Call<CreateVoiceFunction>().AddParams(channel).ExecuteAndGetResult<AudioVoice>();

            switch (limits.Steal)
            {
                case AudioSteal.Reject:
                    return null;

                case AudioSteal.LowestPriority:
                {
                    AudioVoice least = _voices.FindLeastImportant(channel);

                    // Every voice playing matters more than the new sound: the new one is dropped. A one-shot also takes
                    // an equal's voice, one fading out first, then the oldest: the newer moment is the one to hear. A loop
                    // takes an equal's only while it fades out, or loops of one priority asked for again on a full channel
                    // would take each other's voices in turn.
                    if (least == null || least.Priority < priority || (loop && least.Priority == priority && !least.IsStopping))
                        return null;

                    least.Stop();
                    return least;
                }

                default:
                {
                    AudioVoice oldest = _voices.FindOldest(channel);
                    oldest?.Stop();
                    return oldest;
                }
            }
        }
    }
}
