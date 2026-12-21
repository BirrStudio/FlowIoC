using System;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.AudioModule.Data.ValueObjects;
using Modules.AudioModule.Entities;
using Modules.AudioModule.Enums;
using Modules.AudioModule.Models;
using Modules.AudioModule.Shared;
using Modules.AudioModule.Shared.Enums;
using Modules.AudioModule.Signals;
using UnityEngine;

namespace Modules.AudioModule.Services
{
    /// <summary>
    /// The surface hands every call to a command through a signal, so every decision is taken in a
    /// Command and each call is a step the Flow Console shows - except Play, PlayAt, PlayAttached
    /// and a copy's Stop, which a busy scene makes dozens of times a second: they hide their runs,
    /// as a tick does. PlayAttached reads its handle back from the request it hands the command. A
    /// setting goes through the public Incoming - the same signal a Connector carries a settings
    /// screen's toggle to - so a call and a toggle take one road.
    /// </summary>
    public class AudioService : IAudioService
    {
        [Inject] private IAudioSettingsModel _settings { get; set; }
        [Inject] private IAudioBankModel _banks { get; set; }
        [Inject] private IAudioVoiceModel _voices { get; set; }
        [InjectSignal] private AudioInternalSignals _internalSignals { get; set; }
        [InjectSignal] private AudioSignals _signals { get; set; }

        // The one request PlayAttached hands its command: the command answers on it while the signal is dispatched.
        private readonly AttachedSoundVO _attached = new();

        public void Play(AudioKey key) => _internalSignals.Play.Dispatch(key);

        public void PlayAt(AudioKey key, Vector3 position) => _internalSignals.PlayAt.Dispatch(key, position);

        public AudioHandle PlayAttached(AudioKey key, Transform target)
        {
            _attached.Key = key;
            _attached.Target = target;
            _attached.Handle = default;
            _internalSignals.PlayAttached.Dispatch(_attached);
            _attached.Target = null;
            return _attached.Handle;
        }

        public void Stop(AudioKey key) => _internalSignals.Stop.Dispatch(key);

        public void Stop(AudioHandle handle)
        {
            if (!handle.IsEmpty)
                _internalSignals.StopCopy.Dispatch(handle);
        }

        public bool IsPlaying(AudioHandle handle)
        {
            AudioVoice voice = _voices.Find(handle);
            return voice != null && voice.IsBusy && !voice.IsStopping;
        }

        public void PlayMusic(AudioKey key) => _internalSignals.PlayMusic.Dispatch(key);

        public void StopMusic() => _internalSignals.StopMusic.Dispatch();

        public void LoadBank(string module, Action<bool> done = null) => _internalSignals.LoadBank.Dispatch(module, done ?? (_ => { }));

        public void UnloadBank(string module) => _internalSignals.UnloadBank.Dispatch(module);

        public bool IsBankLoaded(string module) => _banks.StateOf(module) == AudioBankState.Loaded;

        public void ApplySnapshot(AudioSnapshot snapshot) => _internalSignals.ApplySnapshot.Dispatch(snapshot);

        public bool IsEnabled(AudioBus bus) => _settings.IsEnabled(bus);

        public float GetVolume(AudioBus bus) => _settings.VolumeOf(bus);

        public void SetEnabled(AudioBus bus, bool on)
        {
            switch (bus)
            {
                case AudioBus.Music: _signals.Incoming.SetMusicEnabled.Dispatch(on); break;
                case AudioBus.Master: _signals.Incoming.SetMasterEnabled.Dispatch(on); break;
                case AudioBus.Ambient: _signals.Incoming.SetAmbientEnabled.Dispatch(on); break;
                default: _signals.Incoming.SetSfxEnabled.Dispatch(on); break;
            }
        }

        public void SetVolume(AudioBus bus, float volume)
        {
            switch (bus)
            {
                case AudioBus.Music: _signals.Incoming.SetMusicVolume.Dispatch(volume); break;
                case AudioBus.Master: _signals.Incoming.SetMasterVolume.Dispatch(volume); break;
                case AudioBus.Ambient: _signals.Incoming.SetAmbientVolume.Dispatch(volume); break;
                default: _signals.Incoming.SetSfxVolume.Dispatch(volume); break;
            }
        }

        public void Mute() => _signals.Incoming.Mute.Dispatch();

        public void Unmute() => _signals.Incoming.Unmute.Dispatch();
    }
}
