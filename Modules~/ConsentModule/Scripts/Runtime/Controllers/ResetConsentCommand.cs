using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.ConsentModule.Models;
using Modules.ConsentModule.Services;

namespace Modules.ConsentModule.Controllers
{
    /// <summary>
    /// "Delete my data". The provider forgets the stored answer - for UMP and MAX, the consent SDK's
    /// own state and the IAB TCF keys - and the module forgets its own, RD_Consent included, so a
    /// reader sees consent unresolved. Nothing asks again this session: the next launch asks like a
    /// first install. Refused while a form is up; a provider that throws is reported and the
    /// module's answer is still forgotten.
    /// </summary>
    internal class ResetConsentCommand : Command
    {
        [Inject] private IConsentModel _model { get; set; }

        public override void Execute()
        {
            if (_model.IsAsking)
            {
                FlowLogger.LogWarning("Reset - refused: a consent form is up; reset once it has answered.");
                Retain();
                Stop();
                return;
            }

            IConsentProvider provider = _model.Provider;

            if (provider != null)
            {
                try
                {
                    provider.Reset();
                }
                catch (Exception exception)
                {
                    FlowLogger.LogError($"Reset - '{provider.Name}' threw on Reset; the module's answer is forgotten all the same: {exception.Message}");
                }
            }

            _model.Clear();
            FlowLogger.Log($"Reset - consent forgotten{(provider != null ? $" by '{provider.Name}'" : string.Empty)}; the next launch asks again.");
        }
    }
}
