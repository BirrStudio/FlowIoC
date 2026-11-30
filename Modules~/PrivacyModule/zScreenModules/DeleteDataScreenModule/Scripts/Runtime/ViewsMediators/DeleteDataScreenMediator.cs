using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.ViewsMediators.Mediator;
using FlowIoC.ScreenModule.Enums;
using FlowIoC.ScreenModule.ViewsMediators.Screen;
using Modules.PrivacyModule.DeleteDataScreenModule.Signals;

namespace Modules.PrivacyModule.DeleteDataScreenModule.ViewsMediators
{
    /// <summary>
    /// The X and Cancel close the screen and announce nothing: nothing outside it needs to know.
    /// Delete closes it before it announces Confirmed, so a second press lands on a screen that is
    /// no longer taking presses and cannot send it twice. The web link is announced and the screen
    /// stays: the page opens over the game, and the player may still come back and cancel.
    /// </summary>
    public class DeleteDataScreenMediator : IMediator
    {
        [Inject] private DeleteDataScreenView _view { get; set; }
        [InjectSignal] private DeleteDataScreenSignals _signals { get; set; }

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
            _view.DeleteConfirmed += OnDeleteConfirmed;
            _view.WebRequestClicked += OnWebRequestClicked;
        }

        private void OnScreenHidden(IScreenBody screen)
        {
            _view.Close -= OnClose;
            _view.DeleteConfirmed -= OnDeleteConfirmed;
            _view.WebRequestClicked -= OnWebRequestClicked;
        }

        private void OnClose()
        {
            if (_view.Data.State != ScreenState.AvailableToSendSignal)
                return;

            _view.Hide();
        }

        private void OnDeleteConfirmed()
        {
            if (_view.Data.State != ScreenState.AvailableToSendSignal)
                return;

            _view.Hide();
            _signals.Outgoing.Confirmed.Dispatch();
        }

        private void OnWebRequestClicked()
        {
            if (_view.Data.State != ScreenState.AvailableToSendSignal)
                return;

            _signals.Outgoing.WebRequestClicked.Dispatch();
        }
    }
}
