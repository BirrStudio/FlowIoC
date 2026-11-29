using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Contexts;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
using FlowIoC.ConsoleModule;
using Modules.AttributionModule.MockAttributionModule.Services;
using Modules.AttributionModule.Services;
#endif

namespace Modules.AttributionModule.MockAttributionModule.RootsContexts
{
    /// <summary>
    /// The mock plug, listed on AttributionServiceRoot's Sub Context Types with AutoSetup on - the
    /// seat the real SDK's plug takes. Its Setup plugs the provider in the Editor and in a
    /// Development Build only: a release build compiles the context empty and plugs nothing.
    /// Moving to the real SDK is replacing this entry with that SDK's plug; two plugs listed
    /// together are refused with an error, whichever sets up second.
    /// </summary>
    [AllowAsSubContext]
    public class MockAttributionServiceContext : Context
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private IAttributionService _attribution;
        private MockAttributionProvider _provider;

        public override void Setup()
        {
            base.Setup();

            _attribution = InjectionBinderCrossContext.GetInstance<IAttributionService>();

            if (_attribution == null)
            {
                FlowLogger.LogError("Setup - IAttributionService is not bound: list this context on AttributionServiceRoot, or put that Root in the scene.");
                return;
            }

            _provider = new MockAttributionProvider();
            _attribution.Plug(_provider);
        }

        public override void DestroyContext()
        {
            // Kept from Setup: the host's own context is destroyed before its sub-contexts.
            if (_provider != null)
                _attribution?.Unplug(_provider);

            base.DestroyContext();
        }
#endif
    }
}
