#if UNITY_EDITOR

using System;
using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.BaseModule.ViewsMediators.View;
using UnityEngine;
using UnityEngine.UI;

namespace Modules.RemoteConfigModule.RemoteConfigTestModule.ViewsMediators
{
    /// <summary>Scene references and raw input: a Fetch now button and a label.</summary>
    [RequireComponent(typeof(ViewInjector))]
    public class RemoteConfigTestView : MonoBehaviour, IView
    {
        public bool IsRegistered { get; set; }

        [SerializeField] private Button _fetchNowButton;
        [SerializeField] private Text _statusLabel;

        public Action OnFetchNow;

        public void SetStatus(string text)
        {
            if (_statusLabel != null)
                _statusLabel.text = text;
        }

        private void OnEnable() => _fetchNowButton?.onClick.AddListener(FetchNow);

        private void OnDisable() => _fetchNowButton?.onClick.RemoveListener(FetchNow);

        private void FetchNow() => OnFetchNow?.Invoke();
    }
}

#endif
