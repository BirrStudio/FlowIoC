using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AdsModule.Data.ValueObjects;
using Modules.AdsModule.Enums;
using Modules.AdsModule.Models;
using Modules.AdsModule.Services;
using Modules.AdsModule.Shared.Data.ValueObjects;
using Modules.AdsModule.Shared.Enums;
using Modules.AdsModule.Signals;

namespace Modules.AdsModule.Controllers
{
    /// <summary>
    /// The one place the banner is decided, run after every change that bears on it. It is up
    /// while the game wants it, it is enabled and ads are not removed: then it is loaded if it is
    /// not, and shown once it is; otherwise a banner on screen is hidden and kept loaded. The game
    /// hears BannerChanged only when what it would see differs from the last announcement.
    /// </summary>
    internal class ApplyBannerCommand : Command
    {
        [Inject] private IAdsModel _model { get; set; }
        [InjectSignal] private AdsInternalSignals _signals { get; set; }
        [InjectSignal] private AdsSignals _ads { get; set; }

        public override void Execute()
        {
            IAdsProvider provider = _model.Provider;
            bool providerReady = provider != null && _model.ProviderState == AdsProviderState.Ready;
            AdSlotVO slot = _model.GetSlot(AdFormat.Banner);
            bool wanted = _model.BannerWanted && _model.BannerEnabled && !_model.AdsRemoved;

            if (providerReady && wanted && slot.State == AdLoadState.Idle)
                _signals.Load.Dispatch(AdFormat.Banner);

            if (providerReady && wanted && slot.State == AdLoadState.Ready && !_model.BannerShown)
                Call(provider, true);
            else if (providerReady && !wanted && _model.BannerShown)
                Call(provider, false);

            bool loaded = slot.State == AdLoadState.Ready;
            var state = new BannerStateVO(loaded, loaded && _model.BannerShown, _model.BannerRect);

            if (state.Equals(_model.BannerState))
                return;

            _model.SetBannerState(state);
            FlowLogger.Log($"Banner - {state}");
            _ads.Outgoing.BannerChanged.Dispatch(state);
        }

        private void Call(IAdsProvider provider, bool show)
        {
            // Shown only once the call went through, so a ShowBanner that threw is tried again at the
            // next change; a HideBanner that threw still counts as hidden, the HUD is not left lifted.
            try
            {
                if (show)
                    provider.ShowBanner(_model.BannerPlacement);
                else
                    provider.HideBanner();

                _model.SetBannerShown(show);
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"Banner - '{provider.Name}' threw on {(show ? "ShowBanner" : "HideBanner")}: {exception.Message}");

                if (!show)
                    _model.SetBannerShown(false);
            }
        }
    }
}
