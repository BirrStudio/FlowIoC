using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Contexts;
using FlowIoC.ConsoleModule;
using Modules.FirebaseInitModule.Services;
using Modules.RemoteConfigModule.FirebaseRemoteConfigModule.Services;
using Modules.RemoteConfigModule.Services;

namespace Modules.RemoteConfigModule.FirebaseRemoteConfigModule.RootsContexts
{
    /// <summary>
    /// The Firebase plug. Listed on RemoteConfigServiceRoot's Sub Context Types; its Setup - the
    /// one phase that may reach across modules - gets the service and plugs the provider. The Root
    /// beside it is for a game that prefers the plug on a Root of its own.
    /// </summary>
    [AllowAsSubContext]
    public class FirebaseRemoteConfigServiceContext : Context
    {
        private IRemoteConfigService _remoteConfig;
        private FirebaseRemoteConfigProvider _provider;

        public override void Setup()
        {
            base.Setup();

            _remoteConfig = InjectionBinderCrossContext.GetInstance<IRemoteConfigService>();

            if (_remoteConfig == null)
            {
                FlowLogger.LogError(
                    "Setup - IRemoteConfigService is not bound: list this context on RemoteConfigServiceRoot, or put that Root in the scene.");
                return;
            }

            // Firebase is checked once for the app, by FirebaseInitModule; the plug waits on it.
            var firebase = InjectionBinderCrossContext.GetInstance<IFirebaseInitService>();

            if (firebase == null)
            {
                FlowLogger.LogError(
                    "Setup - IFirebaseInitService is not bound: put FirebaseInitServiceRoot in the scene. The plug is not plugged.");
                return;
            }

            _provider = new FirebaseRemoteConfigProvider(firebase);
            _remoteConfig.Plug(_provider);
        }

        public override void DestroyContext()
        {
            // The service reference is kept from Setup: at teardown the host's own context is
            // destroyed before its sub-contexts, so its cross-context bindings may already be gone.
            if (_provider != null)
                _remoteConfig?.Unplug(_provider);

            base.DestroyContext();
        }
    }
}
