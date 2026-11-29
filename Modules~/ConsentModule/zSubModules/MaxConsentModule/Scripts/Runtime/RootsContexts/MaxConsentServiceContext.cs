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

            base.DestroyContext();
        }
    }
}
