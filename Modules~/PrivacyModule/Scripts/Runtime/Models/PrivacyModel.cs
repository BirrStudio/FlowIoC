using System;
using System.Linq;
using FlowIoC.BaseModule.Adapters;
using FlowIoC.BaseModule.Constructables;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.ConsentModule.Shared.Data.ValueObjects;
using Modules.ConsentModule.Shared.Enums;
using Modules.PrivacyModule.Constants;
using Modules.PrivacyModule.Data.UnityObjects;
using Modules.PrivacyModule.RootsContexts;
using Modules.PrivacyModule.Shared.Data.UnityObjects;
using UnityEngine;

namespace Modules.PrivacyModule.Models
{
    /// <summary>
    /// The three assets come off the Root adapter, so a Command asks this Model and never reaches
    /// for the adapter itself. SD_Privacy's field is the choice itself - Local Save writes the same
    /// instance. The delete-pending flag is PlayerPrefs, not the save, because the save is what
    /// gets deleted.
    /// </summary>
    internal class PrivacyModel : IPrivacyModel, IConstructable
    {
        [Inject(nameof(PrivacySystemContext))] private GameObject _root { get; set; }

        private CD_Privacy _config;
        private SD_Privacy _save;
        private RD_Privacy _runtime;
        private bool _consentFormAsked;

        public bool IsPostConstructed { get; set; }
        public bool IsDeconstructed { get; set; }

        public bool DoNotSell => _save.DoNotSell;
        public string DeleteDataUrl => _config.DeleteDataUrl;
        public string ReloadSceneName => _config.ReloadSceneName;
        public bool IsDeletePending => PlayerPrefs.GetInt(PrivacyConstants.DELETE_PENDING_KEY, 0) == 1;

        public void PostConstruct()
        {
            var adapter = _root.GetComponent<RootAdapter>();
            CD_Privacy config = adapter.GetScriptable<CD_Privacy>();
            SD_Privacy save = adapter.GetScriptable<SD_Privacy>();
            RD_Privacy runtime = adapter.GetScriptable<RD_Privacy>();

            if (config == null)
                FlowLogger.LogError("PrivacyModel found no CD_Privacy on the Root adapter: the defaults answer, and Delete my data on the web opens nothing.");

            if (save == null)
                FlowLogger.LogError("PrivacyModel found no SD_Privacy on the Root adapter: the do-not-sell choice is not kept across sessions.");

            if (runtime == null)
                FlowLogger.LogError("PrivacyModel found no RD_Privacy on the Root adapter: a settings screen never learns whether to show Your Privacy Choices.");

            _config = config != null ? config : ScriptableObject.CreateInstance<CD_Privacy>();
            _save = save != null ? save : ScriptableObject.CreateInstance<SD_Privacy>();
            _runtime = runtime != null ? runtime : ScriptableObject.CreateInstance<RD_Privacy>();
            _runtime.DoNotSell = _save.DoNotSell;
        }

        public void SetDoNotSell(bool doNotSell)
        {
            _save.DoNotSell = doNotSell;
            _runtime.DoNotSell = doNotSell;
        }

        public bool ShowsUsChoices(string countryCode) =>
            string.IsNullOrEmpty(countryCode)
            || _config.UsCountryCodes.Any(code => string.Equals(code, countryCode, StringComparison.OrdinalIgnoreCase));

        public bool TakeConsentFormRequest(ConsentVO consent)
        {
            if (_consentFormAsked || consent.Consent != ConsentStatus.Unknown || !consent.PrivacyOptionsRequired)
                return false;

            _consentFormAsked = true;
            return true;
        }

        public void PublishConsent(ConsentVO consent) => _runtime.ShowUsChoices = ShowsUsChoices(consent.CountryCode);

        public void MarkDeletePending()
        {
            PlayerPrefs.SetInt(PrivacyConstants.DELETE_PENDING_KEY, 1);
            PlayerPrefs.Save();
        }

        public void ClearDeletePending()
        {
            PlayerPrefs.DeleteKey(PrivacyConstants.DELETE_PENDING_KEY);
            PlayerPrefs.Save();
        }
    }
}
