using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Contexts;
using FlowIoC.ConsoleModule;
using Modules.ConsentModule.MaxConsentModule.Services;
using Modules.ConsentModule.Services;

namespace Modules.ConsentModule.MaxConsentModule.RootsContexts
{
    /// <summary>
    /// The MAX plug. Listed on ConsentServiceRoot's Sub Context Types; its Setup - the one phase that
    /// may reach across modules - gets the service and plugs one provider into both sockets, the
    /// consent form's and the tracking prompt's, because MAX asked both. The Root beside it is for a
    /// game that prefers the plug on a Root of its own.
    /// </summary>
    [AllowAsSubContext]
    public class MaxConsentServiceContext : Context
    {
        private IConsentService _consent;
        private MaxConsentProvider _provider;

        public override void Setup()
        {
            base.Setup();

#if UNITY_EDITOR
            WarnIfNoSdkKey();
#endif

            _consent = InjectionBinderCrossContext.GetInstance<IConsentService>();

            if (_consent == null)
            {
                FlowLogger.LogError("Setup - IConsentService is not bound: list this context on ConsentServiceRoot, or put that Root in the scene.");
                return;
            }

            _provider = new MaxConsentProvider(new TcfStorage());
            _consent.Plug((IConsentProvider) _provider);
            _consent.Plug((ITrackingProvider) _provider);
        }

        public override void DestroyContext()
        {
            // Kept from Setup: the host's own context is destroyed before its sub-contexts.
            if (_provider != null && _consent != null)
            {
                _consent.Unplug((IConsentProvider) _provider);
                _consent.Unplug((ITrackingProvider) _provider);
            }

            _provider?.Detach();

            base.DestroyContext();
        }

#if UNITY_EDITOR
        /// <summary>
        /// Play in the Editor with the plug ticked on and no SDK key: warned here, early and readable,
        /// because MAX then fails inside its own init on a device - the Editor's stub starts regardless. The key is in AppLovin's Integration Manager
        /// (AppLovinSettings, an Editor asset with no runtime getter), read as serialized data so the
        /// plug needs no reference to MAX's Editor assembly. A build carries the key in its manifest.
        /// </summary>
        private void WarnIfNoSdkKey()
        {
            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:AppLovinSettings");
            UnityEngine.Object settings = guids.Length > 0
                ? UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(UnityEditor.AssetDatabase.GUIDToAssetPath(guids[0]))
                : null;
            string key = settings != null ? new UnityEditor.SerializedObject(settings).FindProperty("sdkKey")?.stringValue : null;

            if (!string.IsNullOrWhiteSpace(key) && !key.StartsWith("TODO_"))
                return;

            FlowLogger.LogWarning(
                "Setup - AppLovin MAX has no SDK key (empty or a TODO_ placeholder) in AppLovin's Integration Manager (AppLovinSettings), so MAX will not initialize on a device. "
                + "Fill the key, or switch the plug off until it arrives: untick AutoSetup on MaxConsentServiceContext in ConsentServiceRoot's Sub Context Types. A release build then answers CD_Consent.ReleaseConsentWithoutPlug.");
        }
#endif
    }
}
