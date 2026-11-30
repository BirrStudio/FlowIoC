using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.ConsentModule.Shared.Data.ValueObjects;
using Modules.PrivacyModule.Models;

namespace Modules.PrivacyModule.Controllers
{
    /// <summary>The consent answer arrived: RD_Privacy now says whether a settings screen shows Your Privacy Choices.</summary>
    internal class PublishConsentCommand : Command
    {
        [Inject] private IPrivacyModel _model { get; set; }

        [SignalParam] private ConsentVO _consent { get; set; }

        public override void Execute()
        {
            _model.PublishConsent(_consent);
            FlowLogger.Log($"Execute - PublishConsentCommand | country={_consent.CountryCode} us choices={_model.ShowsUsChoices(_consent.CountryCode)}");
        }
    }
}
