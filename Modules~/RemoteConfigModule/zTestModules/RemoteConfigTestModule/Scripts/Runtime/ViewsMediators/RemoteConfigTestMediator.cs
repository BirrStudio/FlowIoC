#if UNITY_EDITOR

using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.ViewsMediators.Mediator;
using Modules.RemoteConfigModule.RemoteConfigTestModule.Signals;

namespace Modules.RemoteConfigModule.RemoteConfigTestModule.ViewsMediators
{
    public class RemoteConfigTestMediator : IMediator
    {
        [Inject] private RemoteConfigTestView _view { get; set; }
        [InjectSignal] private RemoteConfigTestInternalSignals _signals { get; set; }

        public void OnRegister()
        {
            _view.OnFetchNow += FetchNow;
            _signals.StateChanged.AddListener(OnStateChanged);

            // The view may register after the Roots have launched, so the first report is asked
            // for here as well as from Launch, or the label could keep its placeholder.
            _signals.ReportState.Dispatch();
        }

        public void OnRemove()
        {
            _view.OnFetchNow -= FetchNow;
            _signals.StateChanged.RemoveListener(OnStateChanged);
        }

        private void FetchNow() => _signals.FetchNow.Dispatch();

        private void OnStateChanged(string text) => _view.SetStatus(text);
    }
}

#endif
