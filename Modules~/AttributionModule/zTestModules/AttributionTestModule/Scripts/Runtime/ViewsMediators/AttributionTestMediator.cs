#if UNITY_EDITOR

using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.ViewsMediators.Mediator;
using Modules.AttributionModule.AttributionTestModule.Signals;

namespace Modules.AttributionModule.AttributionTestModule.ViewsMediators
{
    public class AttributionTestMediator : IMediator
    {
        [Inject] private AttributionTestView _view { get; set; }

        [InjectSignal] private AttributionTestInternalSignals _signals { get; set; }

        public void OnRegister()
        {
            _view.OnTrackEvent += TrackEvent;
            _view.OnTrackAdRevenue += TrackAdRevenue;
            _view.OnSharingOff += SharingOff;
            _view.OnGoogleDma += GoogleDma;
            _view.OnInitialize += Initialize;
            _view.OnForgetDevice += ForgetDevice;
            _signals.StateChanged.AddListener(OnStateChanged);

            // The view may register after the Roots have launched, so the first report is asked for
            // here as well as from Launch, or the label could keep its placeholder.
            _signals.ReportState.Dispatch();
        }

        public void OnRemove()
        {
            _view.OnTrackEvent -= TrackEvent;
            _view.OnTrackAdRevenue -= TrackAdRevenue;
            _view.OnSharingOff -= SharingOff;
            _view.OnGoogleDma -= GoogleDma;
            _view.OnInitialize -= Initialize;
            _view.OnForgetDevice -= ForgetDevice;
            _signals.StateChanged.RemoveListener(OnStateChanged);
        }

        private void TrackEvent() => _signals.TrackEvent.Dispatch();
        private void TrackAdRevenue() => _signals.TrackAdRevenue.Dispatch();
        private void SharingOff() => _signals.SharingOff.Dispatch();
        private void GoogleDma() => _signals.GoogleDma.Dispatch();
        private void Initialize() => _signals.Initialize.Dispatch();
        private void ForgetDevice() => _signals.ForgetDevice.Dispatch();

        private void OnStateChanged(string text) => _view.SetStatus(text);
    }
}

#endif
