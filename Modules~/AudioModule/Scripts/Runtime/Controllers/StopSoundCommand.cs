using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.AudioModule.Entities;
using Modules.AudioModule.Models;
using Modules.AudioModule.Shared;
using Modules.AudioModule.Shared.Enums;

namespace Modules.AudioModule.Controllers
{
    /// <summary>
    /// Every voice that plays the key - a loop, or a one-shot not yet over - fades out over the settings' Stop Fade and
    /// is free again at its end. Music is left to StopMusic.
    /// </summary>
    internal class StopSoundCommand : Command
    {
        [SignalParam] private AudioKey _key { get; set; }

        [Inject] private IAudioSettingsModel _settings { get; set; }
        [Inject] private IAudioVoiceModel _voices { get; set; }

        public override void Execute()
        {
            float fade = _settings.Settings.StopFade;

            foreach (AudioVoice voice in _voices.All)
            {
                if (voice.Channel != AudioChannel.Music && voice.IsBusy && !voice.IsStopping && voice.Key == _key)
                    voice.FadeTo(0f, fade, true);
            }
        }
    }
}
