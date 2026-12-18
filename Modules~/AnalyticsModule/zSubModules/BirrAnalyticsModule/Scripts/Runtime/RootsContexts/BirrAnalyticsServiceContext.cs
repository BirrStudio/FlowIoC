using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Contexts;
using FlowIoC.BaseModule.SharedData;
using FlowIoC.ConsoleModule;
using Modules.AnalyticsModule.BirrAnalyticsModule.Data.UnityObjects;
using Modules.AnalyticsModule.BirrAnalyticsModule.Services;
using Modules.AnalyticsModule.Services;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.RootsContexts
{
    /// <summary>
    /// The Birr Projects plug. Listed on AnalyticsServiceRoot's Sub Context Types; its Setup - the
    /// one phase that may reach across modules - reads the CD_BirrAnalytics the game filed as
    /// shared, gets the service and plugs the provider. The Root beside it is for a game that
    /// prefers the plug on a Root of its own.
    /// </summary>
    [AllowAsSubContext]
    public class BirrAnalyticsServiceContext : Context
    {
        private IAnalyticsService _analytics;
        private BirrAnalyticsProvider _provider;

        public override void Setup()
        {
            base.Setup();

            _analytics = InjectionBinderCrossContext.GetInstance<IAnalyticsService>();

            if (_analytics == null)
            {
                FlowLogger.LogError(
                    "Setup - IAnalyticsService is not bound: list this context on AnalyticsServiceRoot, or put that Root in the scene.");
                return;
            }

            // A missing filing is reported by the shared data model itself, with the one fix;
            // the provider then answers that it cannot initialize.
            CD_BirrAnalytics config = InjectionBinderCrossContext.GetInstance<ISharedDataModel>().GetScriptable<CD_BirrAnalytics>();

            _provider = new BirrAnalyticsProvider(config);
            _analytics.Plug(_provider);
        }

        // Unity's OnApplicationPause reaches a hosted context through the Root it is listed on.
        public override void PauseContext()
        {
            base.PauseContext();
            _provider?.Pause();
        }

        public override void ResumeContext()
        {
            base.ResumeContext();
            _provider?.Resume();
        }

        public override void DestroyContext()
        {
            // The service reference is kept from Setup: at teardown the host's own context is
            // destroyed before its sub-contexts, so its cross-context bindings may already be gone.
            if (_provider != null)
            {
                _provider.Shutdown();
                _analytics?.Unplug(_provider);
            }

            base.DestroyContext();
        }
    }
}
