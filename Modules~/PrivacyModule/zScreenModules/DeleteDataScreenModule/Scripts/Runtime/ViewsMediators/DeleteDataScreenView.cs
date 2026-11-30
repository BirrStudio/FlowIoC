using System;
using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.ScreenModule.ViewsMediators.Screen;
using UnityEngine;
using UnityEngine.UI;

namespace Modules.PrivacyModule.DeleteDataScreenModule.ViewsMediators
{
    /// <summary>
    /// The Delete my data confirmation: a dark backdrop, a card with the question, Delete and
    /// Cancel, an X, and a link to ask for deletion on the web instead. It opens and closes without
    /// an animation; a game that wants one adds it here, and HasShowAnimation on the context.
    /// </summary>
    [RequireComponent(typeof(ViewInjector))]
    public class DeleteDataScreenView : ScreenView
    {
        [SerializeField] private Button _close;
        [SerializeField] private Button _cancel;
        [SerializeField] private Button _delete;

        [SerializeField] [Tooltip("The link under the text: a deletion requested on the web page instead. The screen stays up.")]
        private Button _webRequest;

        [SerializeField] [Tooltip("A button on the backdrop: a press outside the card is a press on X - nothing is deleted.")]
        private Button _backdrop;

        /// <summary>The X, Cancel or the backdrop was pressed.</summary>
        public Action Close;

        /// <summary>Delete was pressed.</summary>
        public Action DeleteConfirmed;

        /// <summary>The web request link was pressed.</summary>
        public Action WebRequestClicked;

        /// <summary>The buttons are wired here and not in Awake: the screen is pooled, so it opens many times and Awake runs once.</summary>
        private void OnEnable()
        {
            _close.onClick.AddListener(() => Close?.Invoke());
            _cancel.onClick.AddListener(() => Close?.Invoke());
            _backdrop.onClick.AddListener(() => Close?.Invoke());
            _delete.onClick.AddListener(() => DeleteConfirmed?.Invoke());
            _webRequest.onClick.AddListener(() => WebRequestClicked?.Invoke());
        }

        private void OnDisable()
        {
            _close.onClick.RemoveAllListeners();
            _cancel.onClick.RemoveAllListeners();
            _backdrop.onClick.RemoveAllListeners();
            _delete.onClick.RemoveAllListeners();
            _webRequest.onClick.RemoveAllListeners();
        }
    }
}
