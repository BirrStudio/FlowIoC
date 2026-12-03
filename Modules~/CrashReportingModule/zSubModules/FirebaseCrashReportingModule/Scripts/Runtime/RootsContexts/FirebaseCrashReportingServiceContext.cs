using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Contexts;
using FlowIoC.ConsoleModule;
using Modules.CrashReportingModule.FirebaseCrashReportingModule.Services;
using Modules.CrashReportingModule.Services;
using Modules.FirebaseInitModule.Services;

namespace Modules.CrashReportingModule.FirebaseCrashReportingModule.RootsContexts
{
    /// <summary>
    /// The Crashlytics plug. Listed on CrashReportingServiceRoot's Sub Context Types; its Setup - the
    /// one phase that may reach across modules - gets the service and FirebaseInit and plugs the
    /// provider, so the Root's seat does not matter to either. The Root beside it is for a game that
    /// prefers the plug on a Root of its own.
    /// </summary>
    [AllowAsSubContext]
    public class FirebaseCrashReportingServiceContext : Context
    {
        private ICrashReportingService _crashReporting;
        private FirebaseCrashReportingProvider _provider;

        public override void Setup()
        {
            base.Setup();

            _crashReporting = InjectionBinderCrossContext.GetInstance<ICrashReportingService>();

            if (_crashReporting == null)
            {
                FlowLogger.LogError(
                    "Setup - ICrashReportingService is not bound: list this context on CrashReportingServiceRoot, or put that Root in the scene.");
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

            _provider = new FirebaseCrashReportingProvider(firebase);
            _crashReporting.Plug(_provider);
        }

        public override void DestroyContext()
        {
            // The service reference is kept from Setup: at teardown the host's own context is
            // destroyed before its sub-contexts, so its cross-context bindings may already be gone.
            if (_provider != null)
                _crashReporting?.Unplug(_provider);

            base.DestroyContext();
        }
    }
}
