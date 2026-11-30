using System;
using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.ScreenModule.ViewsMediators.Screen;
using UnityEngine;
using UnityEngine.UI;

namespace Modules.PrivacyModule.PrivacyChoicesScreenModule.ViewsMediators
{
    /// <summary>
    /// The US Your Privacy Choices screen: one row, "Do not sell or share my personal information",
    /// with a toggle beside it. The toggle shows the value it was given and flips its own look on a
    /// press, so the player sees the change at once; what the choice does is announced, not decided
    /// here. It opens and closes without an animation.
    /// </summary>
    [RequireComponent(typeof(ViewInjector))]
    public class PrivacyChoicesScreenView : ScreenView
    {
        [SerializeField] private Button _close;

        [SerializeField] [Tooltip("A button on the backdrop: a press outside the card closes the screen, like the X.")]
        private Button _backdrop;

        [SerializeField] [Tooltip("The do-not-sell toggle.")]
        private Button _doNotSell;

        [SerializeField] [Tooltip("Shown while the player opts out of selling and sharing.")]
        private GameObject _doNotSellOn;

        [SerializeField] [Tooltip("Shown while selling and sharing are allowed.")]
        private GameObject _doNotSellOff;

        /// <summary>The X or the backdrop was pressed.</summary>
        public Action Close;

        /// <summary>The toggle was pressed: the value it now shows.</summary>
        public Action<bool> DoNotSellToggled;

        /// <summary>What the toggle shows: on while the player opts out of selling and sharing.</summary>
        public bool DoNotSell { get; private set; }

        /// <summary>Set before Show by the Command that opens the screen, from the saved choice.</summary>
        public void SetDoNotSell(bool doNotSell)
        {
            DoNotSell = doNotSell;
            _doNotSellOn.SetActive(doNotSell);
            _doNotSellOff.SetActive(!doNotSell);
        }

        /// <summary>The buttons are wired here and not in Awake: the screen is pooled, so it opens many times and Awake runs once.</summary>
        private void OnEnable()
        {
            _close.onClick.AddListener(() => Close?.Invoke());
            _backdrop.onClick.AddListener(() => Close?.Invoke());
            _doNotSell.onClick.AddListener(OnDoNotSellPressed);
        }

        private void OnDisable()
        {
            _close.onClick.RemoveAllListeners();
            _backdrop.onClick.RemoveAllListeners();
            _doNotSell.onClick.RemoveAllListeners();
        }

        private void OnDoNotSellPressed()
        {
            SetDoNotSell(!DoNotSell);
            DoNotSellToggled?.Invoke(DoNotSell);
        }
    }
}
