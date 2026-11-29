#if UNITY_EDITOR

using System;
using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.BaseModule.ViewsMediators.View;
using UnityEngine;
using UnityEngine.UI;

namespace Modules.AttributionModule.AttributionTestModule.ViewsMediators
{
    /// <summary>Scene references and raw input: six buttons and a label.</summary>
    [RequireComponent(typeof(ViewInjector))]
    public class AttributionTestView : MonoBehaviour, IView
    {
        public bool IsRegistered { get; set; }

        [SerializeField] private Button _trackEventButton;
        [SerializeField] private Button _trackAdRevenueButton;
        [SerializeField] private Button _sharingOffButton;
        [SerializeField] private Button _googleDmaButton;
        [SerializeField] private Button _initializeButton;
        [SerializeField] private Button _forgetDeviceButton;
        [SerializeField] private Text _statusLabel;

        public Action OnTrackEvent;
        public Action OnTrackAdRevenue;
        public Action OnSharingOff;
        public Action OnGoogleDma;
        public Action OnInitialize;
        public Action OnForgetDevice;

        public void SetStatus(string text)
        {
            if (_statusLabel != null)
                _statusLabel.text = text;
        }

        private void OnEnable()
        {
            _trackEventButton?.onClick.AddListener(TrackEvent);
            _trackAdRevenueButton?.onClick.AddListener(TrackAdRevenue);
            _sharingOffButton?.onClick.AddListener(SharingOff);
            _googleDmaButton?.onClick.AddListener(GoogleDma);
            _initializeButton?.onClick.AddListener(Initialize);
            _forgetDeviceButton?.onClick.AddListener(ForgetDevice);
        }

        private void OnDisable()
        {
            _trackEventButton?.onClick.RemoveListener(TrackEvent);
            _trackAdRevenueButton?.onClick.RemoveListener(TrackAdRevenue);
            _sharingOffButton?.onClick.RemoveListener(SharingOff);
            _googleDmaButton?.onClick.RemoveListener(GoogleDma);
            _initializeButton?.onClick.RemoveListener(Initialize);
            _forgetDeviceButton?.onClick.RemoveListener(ForgetDevice);
        }

        private void TrackEvent() => OnTrackEvent?.Invoke();
        private void TrackAdRevenue() => OnTrackAdRevenue?.Invoke();
        private void SharingOff() => OnSharingOff?.Invoke();
        private void GoogleDma() => OnGoogleDma?.Invoke();
        private void Initialize() => OnInitialize?.Invoke();
        private void ForgetDevice() => OnForgetDevice?.Invoke();
    }
}

#endif
