using FlowIoC.BaseModule.Contexts;
using FlowIoC.BaseModule.Controller.Commands;
using Modules.AnalyticsModule.Services;
using Modules.AttributionModule.Services;
using Modules.ConsentModule.Services;
using Modules.LocalSaveModule.Services;
using Modules.PrivacyModule.Constants;
using Modules.PrivacyModule.Controllers;
using Modules.PrivacyModule.Models;
using Modules.PrivacyModule.Signals;

namespace Modules.PrivacyModule.RootsContexts
{
    /// <summary>
    /// The player's privacy. Its Root binds ahead of Consent, Analytics, Ads and Attribution, so that
    /// its Launch - the first of every SDK module's - finishes a deletion a kill left half done and
    /// hands out the saved do-not-sell choice before anything else starts.
    /// </summary>
    public class PrivacySystemContext : Context
    {
        private PrivacySignals _signals;
        private PrivacyInternalSignals _internalSignals;

        public override void SignalBindings()
        {
            base.SignalBindings();
            _internalSignals = InjectionBinder.Bind<PrivacyInternalSignals>();
            _signals = InjectionBinderCrossContext.Bind<PrivacySignals>();
        }

        public override void InjectionBindings()
        {
            base.InjectionBindings();
            InjectionBinder.Bind<IPrivacyModel, PrivacyModel>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();

            // Delete my data: the flag reaches the disk first, the game hears that a deletion is
            // under way, then every store of the player's data Privacy knows goes - the analytics
            // data, the attribution record of the device, the consent answer, the save, the prefs -
            // the flag last; the scene is reloaded so every module rebuilds from the reset data as
            // on a first launch, rather than being refreshed in place.
            CommandBinder.Bind(_signals.Incoming.DeleteData)
                .ToSequence<MarkDeletePendingCommand>()
                .ToSequence<SignalDispatchCommand>(_signals.Outgoing.DataDeleting)
                .ToSequence<IAnalyticsService.Commands.ResetData>()
                .ToSequence<IAttributionService.Commands.ForgetDevice>()
                .ToSequence<IConsentService.Commands.Reset>()
                .ToSequence<ILocalSaveService.Commands.ResetAll>()
                .ToSequence<ClearPlayerPrefsCommand>()
                .ToSequence<ClearDeletePendingCommand>()
                .ToSequence<ReloadSceneCommand>();

            // A deletion a kill left unfinished is finished at the next launch, the same steps in
            // the same order. The other modules have already read the save by now, so the scene is
            // reloaded here too rather than trusting what they cached from it.
            CommandBinder.Bind(_internalSignals.Launched)
                .ToSequence<JudgeDeletePendingCommand>()
                .ToSequence<SignalDispatchCommand>(_signals.Outgoing.DataDeleting)
                .ToSequence<IAnalyticsService.Commands.ResetData>()
                .ToSequence<IAttributionService.Commands.ForgetDevice>()
                .ToSequence<IConsentService.Commands.Reset>()
                .ToSequence<ILocalSaveService.Commands.ResetAll>()
                .ToSequence<ClearPlayerPrefsCommand>()
                .ToSequence<ClearDeletePendingCommand>()
                .ToSequence<ReloadSceneCommand>();

            CommandBinder.Bind(_signals.Incoming.SetDoNotSell)
                .ToSequence<SetDoNotSellCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PrivacyConstants.SAVE);

            // Every consent answer: the US button follows the country, and an answer with no consent
            // where one is required - right after a deletion - opens the form again.
            CommandBinder.Bind(_signals.Incoming.ConsentResolved)
                .ToSequence<PublishConsentCommand>()
                .ToSequence<JudgeConsentFormCommand>()
                .ToSequence<SignalDispatchCommand>(_signals.Outgoing.ConsentFormRequested);

            CommandBinder.Bind(_internalSignals.ApplyChoices).ToSequence<AnnounceDoNotSellCommand>();

            CommandBinder.Bind(_signals.Incoming.OpenPrivacyChoices).ToSequence<RequestPrivacyChoicesScreenCommand>();
            CommandBinder.Bind(_signals.Incoming.OpenDeleteDataUrl).ToSequence<OpenDeleteDataUrlCommand>();
        }

        public override void Launch()
        {
            base.Launch();
            _internalSignals.Launched.Dispatch();
            _internalSignals.ApplyChoices.Dispatch();
        }
    }
}
