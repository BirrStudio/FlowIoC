using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.ViewsMediators.Mediator;
using FlowIoC.ScreenModule.Enums;
using FlowIoC.ScreenModule.ViewsMediators.Screen;
using Modules.PrivacyModule.PrivacyChoicesScreenModule.Signals;

namespace Modules.PrivacyModule.PrivacyChoicesScreenModule.ViewsMediators
{
    /// <summary>
    /// The X and the backdrop close the screen and announce nothing. Every press on the toggle is
    /// announced with the value it now shows; Privacy saves it and hands it to the SDKs.
    /// </summary>
    public class PrivacyChoicesScreenMediator : IMediator
    {
        [Inject] private PrivacyChoicesScreenView _view { get; set; }
        [InjectSignal] private PrivacyChoicesScreenSignals _signals { get; set; }

        public virtual void OnRegister()
        {
            _view.ShowCompleted += OnScreenShown;
            _view.HideCompleted += OnScreenHidden;
        }

        public virtual void OnRemove()
        {
            _view.ShowCompleted -= OnScreenShown;
            _view.HideCompleted -= OnScreenHidden;
        }

        private void OnScreenShown(IScreenBody screen)
        {
            _view.Close += OnClose;
            _view.DoNotSellToggled += OnDoNotSellToggled;
        }

        private void OnScreenHidden(IScreenBody screen)
        {
            _view.Close -= OnClose;
            _view.DoNotSellToggled -= OnDoNotSellToggled;
        }

        private void OnClose()
        {
            if (_view.Data.State != ScreenState.AvailableToSendSignal)
                return;

            _view.Hide();
        }

        private void OnDoNotSellToggled(bool doNotSell)
        {
            if (_view.Data.State != ScreenState.AvailableToSendSignal)
                return;

            _signals.Outgoing.DoNotSellToggled.Dispatch(doNotSell);
        }
    }
}
