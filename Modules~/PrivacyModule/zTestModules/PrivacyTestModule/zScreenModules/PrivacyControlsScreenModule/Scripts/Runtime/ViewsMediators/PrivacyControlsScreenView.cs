#if UNITY_EDITOR
using System;
using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.ScreenModule.ViewsMediators.Screen;
using UnityEngine;
using UnityEngine.UI;

namespace Modules.PrivacyModule.PrivacyTestModule.PrivacyControlsScreenModule.ViewsMediators
{
    [RequireComponent(typeof(ViewInjector))]
    public class PrivacyControlsScreenView : ScreenView
    {
        [SerializeField] private Button _deleteMyData;
        [SerializeField] private Button _privacyChoices;

        public Action DeleteMyDataClicked;
        public Action PrivacyChoicesClicked;

        /// <summary>The buttons are wired here and not in Awake: the screen is pooled.</summary>
        private void OnEnable()
        {
            _deleteMyData.onClick.AddListener(() => DeleteMyDataClicked?.Invoke());
            _privacyChoices.onClick.AddListener(() => PrivacyChoicesClicked?.Invoke());
        }

        private void OnDisable()
        {
            _deleteMyData.onClick.RemoveAllListeners();
            _privacyChoices.onClick.RemoveAllListeners();
        }
    }
}
#endif
