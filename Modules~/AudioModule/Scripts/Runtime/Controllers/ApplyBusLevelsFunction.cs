using FlowIoC.BaseModule.Function.VoidFunctions;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AudioModule.Data.UnityObjects;
using Modules.AudioModule.Models;
using Modules.AudioModule.Shared.Enums;

namespace Modules.AudioModule.Controllers
{
    /// <summary>
    /// Writes every level onto the mixer's exposed volume for it, in decibels. A level whose parameter the settings leave
    /// empty has none in this mixer and is passed over.
    /// </summary>
    internal class ApplyBusLevelsFunction : FunctionVoid
    {
        [Inject] private IAudioSettingsModel _settings { get; set; }

        public override void Execute()
        {
            CD_AudioSettings settings = _settings.Settings;

            if (settings.Mixer == null)
                return;

            Apply(settings, AudioBus.Master);
            Apply(settings, AudioBus.Music);
            Apply(settings, AudioBus.Sfx);
            Apply(settings, AudioBus.Ambient);
        }

        private void Apply(CD_AudioSettings settings, AudioBus bus)
        {
            string parameter = settings.ParameterOf(bus);

            if (string.IsNullOrEmpty(parameter))
                return;

            if (!settings.Mixer.SetFloat(parameter, _settings.DecibelsOf(bus)))
                FlowLogger.LogWarning($"ApplyBusLevels - the mixer {settings.Mixer.name} exposes no parameter called {parameter}, so the {bus} level does nothing. Expose the group's volume under that name, or change the name on CD_AudioSettings.");
        }
    }
}
