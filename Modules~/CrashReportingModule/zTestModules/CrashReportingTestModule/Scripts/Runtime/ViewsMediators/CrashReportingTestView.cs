#if UNITY_EDITOR

using System;
using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.BaseModule.ViewsMediators.View;
using UnityEngine;
using UnityEngine.UI;

namespace Modules.CrashReportingModule.CrashReportingTestModule.ViewsMediators
{
    /// <summary>Scene references and raw input: six buttons and a label.</summary>
    [RequireComponent(typeof(ViewInjector))]
    public class CrashReportingTestView : MonoBehaviour, IView
    {
        public bool IsRegistered { get; set; }

        [SerializeField] private Button _logErrorButton;
        [SerializeField] private Button _logExceptionButton;
        [SerializeField] private Button _breadcrumbButton;
        [SerializeField] private Button _testCrashButton;
        [SerializeField] private Button _providerReadyButton;
        [SerializeField] private Button _providerFailedButton;
        [SerializeField] private Text _statusLabel;

        public Action OnLogError;
        public Action OnLogException;
        public Action OnBreadcrumb;
        public Action OnTestCrash;
        public Action<bool> OnAnswerProvider;

        public void SetStatus(string text)
        {
            if (_statusLabel != null)
                _statusLabel.text = text;
        }

        private void OnEnable()
        {
            _logErrorButton?.onClick.AddListener(LogError);
            _logExceptionButton?.onClick.AddListener(LogException);
            _breadcrumbButton?.onClick.AddListener(Breadcrumb);
            _testCrashButton?.onClick.AddListener(TestCrash);
            _providerReadyButton?.onClick.AddListener(ProviderReady);
            _providerFailedButton?.onClick.AddListener(ProviderFailed);
        }

        private void OnDisable()
        {
            _logErrorButton?.onClick.RemoveListener(LogError);
            _logExceptionButton?.onClick.RemoveListener(LogException);
            _breadcrumbButton?.onClick.RemoveListener(Breadcrumb);
            _testCrashButton?.onClick.RemoveListener(TestCrash);
            _providerReadyButton?.onClick.RemoveListener(ProviderReady);
            _providerFailedButton?.onClick.RemoveListener(ProviderFailed);
        }

        private void LogError() => OnLogError?.Invoke();
        private void LogException() => OnLogException?.Invoke();
        private void Breadcrumb() => OnBreadcrumb?.Invoke();
        private void TestCrash() => OnTestCrash?.Invoke();
        private void ProviderReady() => OnAnswerProvider?.Invoke(true);
        private void ProviderFailed() => OnAnswerProvider?.Invoke(false);
    }
}

#endif
