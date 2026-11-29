using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Contexts;
using FlowIoC.BaseModule.SharedData;
using FlowIoC.ConsoleModule;
using Modules.AttributionModule.AdjustAttributionModule.Data.UnityObjects;
using Modules.AttributionModule.AdjustAttributionModule.Services;
using Modules.AttributionModule.Services;

namespace Modules.AttributionModule.AdjustAttributionModule.RootsContexts
{
    /// <summary>
    /// The Adjust plug. Listed on AttributionServiceRoot's Sub Context Types; its Setup - the one
    /// phase that may reach across modules - reads CD_AdjustAttribution off the shared data and
    /// plugs the provider. The Root beside it is for a game that prefers the plug on a Root of its own.
    /// </summary>
    [AllowAsSubContext]
    public class AdjustAttributionServiceContext : Context
    {
        private IAttributionService _attribution;
        private AdjustAttributionProvider _provider;

        public override void Setup()
        {
            base.Setup();

            _attribution = InjectionBinderCrossContext.GetInstance<IAttributionService>();

            if (_attribution == null)
            {
                FlowLogger.LogError("Setup - IAttributionService is not bound: list this context on AttributionServiceRoot, or put that Root in the scene.");
                return;
            }

            // A missing filing is reported by the shared data model itself; the provider then refuses to start.
            CD_AdjustAttribution asset = InjectionBinderCrossContext.GetInstance<ISharedDataModel>().GetScriptable<CD_AdjustAttribution>();
            WarnIfNoAppToken(asset);
            _provider = new AdjustAttributionProvider(asset != null ? asset.Settings : null);
            _attribution.Plug(_provider);
        }

        public override void DestroyContext()
        {
            // Kept from Setup: the host's own context is destroyed before its sub-contexts.
            if (_provider != null)
                _attribution?.Unplug(_provider);

            base.DestroyContext();
        }

        /// <summary>
        /// The plug ticked on with no app token for the platform being built: warned at Setup, the
        /// early and readable report - Initialize refuses to start Adjust later on its own.
        /// </summary>
        private void WarnIfNoAppToken(CD_AdjustAttribution asset)
        {
#if UNITY_IOS
            const string PLATFORM = "iOS";
            string token = asset != null && asset.Settings != null ? asset.Settings.IosAppToken : null;
#else
            const string PLATFORM = "Android";
            string token = asset != null && asset.Settings != null ? asset.Settings.AndroidAppToken : null;
#endif

            if (!string.IsNullOrWhiteSpace(token) && !token.StartsWith("TODO_"))
                return;

            FlowLogger.LogWarning(
                $"Setup - Adjust has no {PLATFORM} app token ({(asset == null ? "CD_AdjustAttribution is not filed on AttributionServiceRoot's Shared Scriptables" : "CD_AdjustAttribution's token is empty")}), so Adjust will not start. "
                + "Fill it, or switch the plug off until it arrives: untick AutoSetup on AdjustAttributionServiceContext in AttributionServiceRoot's Sub Context Types. Attribution then queues its sends, capped.");
        }
    }
}
