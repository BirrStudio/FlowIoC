using System;
using System.IO;
using FlowIoC.ConsoleModule;
using Modules.AnalyticsModule.BirrAnalyticsModule.Data.UnityObjects;
using Modules.AnalyticsModule.Data.ValueObjects;
using Modules.AnalyticsModule.Services;
using UnityEngine;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>
    /// Birr Projects behind the socket. The work is the tracker's; this class builds it from the
    /// game's CD_BirrAnalytics, tells it when the app loses and regains focus, and maps the socket's
    /// calls: consent is Google consent mode's analytics_storage. No user id and no user property
    /// is sent - the install's pseudonymous id is the only identity the contract allows.
    /// </summary>
    public class BirrAnalyticsProvider : IAnalyticsProvider
    {
        private readonly CD_BirrAnalytics _config;
        private BirrAnalyticsTracker _tracker;
        private bool _userIdReported;
        private bool _userPropertyReported;

        public BirrAnalyticsProvider(CD_BirrAnalytics config) => _config = config;

        public string Name => "Birr";

        public void Initialize(Action<bool> ready)
        {
            if (_config == null || string.IsNullOrEmpty(_config.Settings.Game) || string.IsNullOrEmpty(_config.Settings.Key))
            {
                FlowLogger.LogError("Initialize - CD_BirrAnalytics needs its Game and Key from Birr Projects; nothing is collected for Birr.");
                ready(false);
                return;
            }

            IBirrTransport transport = Application.isEditor && !_config.Settings.SendFromEditor
                ? new EditorLogBirrTransport()
                : new UnityWebRequestBirrTransport(_config.Settings.RequestTimeoutSeconds);

            _tracker = new BirrAnalyticsTracker(_config.Settings, new SystemBirrClock(),
                new FileBirrStorage(Path.Combine(Application.persistentDataPath, "BirrAnalytics")), transport, new UnityBirrDevice());

            _tracker.Start();
            Application.focusChanged += OnFocusChanged;
            Application.quitting += OnQuitting;
            FlowLogger.Log($"Initialize - Birr is up in {_tracker.Mode} mode, session {_tracker.Session}.");
            ready(true);
        }

        public void Log(AnalyticsEventVO analyticsEvent) => _tracker?.Log(analyticsEvent);

        public void SetUserProperty(string name, string value)
        {
            if (_userPropertyReported)
                return;

            _userPropertyReported = true;
            FlowLogger.Log($"SetUserProperty - Birr Projects takes no user properties; '{name}' and the ones after it are not sent there.");
        }

        public void SetUserId(string userId)
        {
            if (_userIdReported)
                return;

            _userIdReported = true;
            FlowLogger.Log("SetUserId - Birr Projects takes no user id; the install's own id is the only identity sent there.");
        }

        public void SetConsent(AnalyticsConsentVO consent) => _tracker?.SetConsent(consent.AnalyticsStorage);

        public void ResetData() => _tracker?.ResetData();

        /// <summary>Called when the plug is unplugged: the session is banked as if the app had gone to the background.</summary>
        public void Shutdown()
        {
            Application.focusChanged -= OnFocusChanged;
            Application.quitting -= OnQuitting;
            _tracker?.Pause();
        }

        private void OnFocusChanged(bool focused)
        {
            if (focused)
                _tracker.Resume();
            else
                _tracker.Pause();
        }

        private void OnQuitting() => _tracker.Pause();
    }
}
