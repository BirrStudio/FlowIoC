#if UNITY_EDITOR
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.ViewsMediators.Mediator;
using FlowIoC.ScreenModule.Enums;
using FlowIoC.ScreenModule.ViewsMediators.Screen;
using Modules.PrivacyModule.PrivacyTestModule.PrivacyControlsScreenModule.Signals;

namespace Modules.PrivacyModule.PrivacyTestModule.PrivacyControlsScreenModule.ViewsMediators
{
    public class PrivacyControlsScreenMediator : IMediator
    {
        [Inject] private PrivacyControlsScreenView _view { get; set; }
        [InjectSignal] private PrivacyControlsScreenSignals _signals { get; set; }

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
            _view.DeleteMyDataClicked += OnDeleteMyData;
            _view.PrivacyChoicesClicked += OnPrivacyChoices;
        }

        private void OnScreenHidden(IScreenBody screen)
        {
            _view.DeleteMyDataClicked -= OnDeleteMyData;
            _view.PrivacyChoicesClicked -= OnPrivacyChoices;
        }

        private void OnDeleteMyData()
        {
            if (_view.Data.State == ScreenState.AvailableToSendSignal)
                _signals.Outgoing.DeleteMyDataClicked.Dispatch();
        }

        private void OnPrivacyChoices()
        {
            if (_view.Data.State == ScreenState.AvailableToSendSignal)
                _signals.Outgoing.PrivacyChoicesClicked.Dispatch();
        }
    }
}
#endif
