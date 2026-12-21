using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Function.Provider;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AudioModule.Constants;
using Modules.AudioModule.Models;
using Modules.AudioModule.Shared.Enums;
using UnityEngine;

namespace Modules.AudioModule.Controllers
{
    /// <summary>The player's stored choices into the model, and onto the mixer. Nothing stored means on and full.</summary>
    internal class ApplyStoredSettingsCommand : Command
    {
        [Inject] private IAudioSettingsModel _settings { get; set; }
        [Inject] private IFunctionProvider _functions { get; set; }

        public override void Execute()
        {
            Read(AudioBus.Music);
            Read(AudioBus.Sfx);
            Read(AudioBus.Master);
            Read(AudioBus.Ambient);

            if (_settings.Settings.Mixer == null)
                FlowLogger.LogWarning("ApplyStoredSettings - CD_AudioSettings has no mixer, so the music and sound levels and the snapshots do nothing. File the module's CD_AudioSettings on AudioServiceRoot, or give yours a mixer.");

            _functions.Call<ApplyBusLevelsFunction>().Execute();
        }

        private void Read(AudioBus bus)
        {
            _settings.SetEnabled(bus, PlayerPrefs.GetInt(AudioConstants.EnabledKeyOf(bus), 1) == 1);
            _settings.SetVolume(bus, PlayerPrefs.GetFloat(AudioConstants.VolumeKeyOf(bus), 1f));
        }
    }
}
