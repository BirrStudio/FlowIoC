using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.AudioModule.Entities;
using Modules.AudioModule.Models;
using Modules.AudioModule.Shared;

namespace Modules.AudioModule.Controllers
{
    /// <summary>
    /// The one copy a handle names fades out over the settings' Stop Fade, if its voice still plays it. Every other copy of
    /// the sound plays on.
    /// </summary>
    internal class StopSoundCopyCommand : Command
    {
        [SignalParam] private AudioHandle _handle { get; set; }

        [Inject] private IAudioSettingsModel _settings { get; set; }
        [Inject] private IAudioVoiceModel _voices { get; set; }

        public override void Execute()
        {
            AudioVoice voice = _voices.Find(_handle);
            if (voice != null && voice.IsBusy && !voice.IsStopping)
                voice.FadeTo(0f, _settings.Settings.StopFade, true);
        }
    }
}
