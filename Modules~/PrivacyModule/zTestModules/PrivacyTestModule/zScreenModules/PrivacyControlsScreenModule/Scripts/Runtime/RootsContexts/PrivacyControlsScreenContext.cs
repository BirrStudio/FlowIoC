#if UNITY_EDITOR
using Modules.PrivacyModule.PrivacyTestModule.PrivacyControlsScreenModule.Signals;
using FlowIoC.ScreenModule.Data;
using FlowIoC.ScreenModule.Enums;
using FlowIoC.ScreenModule.RootsContexts;
using Modules.PrivacyModule.PrivacyTestModule.PrivacyControlsScreenModule.ViewsMediators;

namespace Modules.PrivacyModule.PrivacyTestModule.PrivacyControlsScreenModule.RootsContexts
{
    public class PrivacyControlsScreenContext : ScreenSubContext<PrivacyControlsScreenView, PrivacyControlsScreenMediator>
    {
        protected override ScreenCVO Screen => new()
        {
            ManagerId = 0,
            Layer = 5,
            Tag = ScreenTag.Default,
            Load = ScreenLoadCVO.Resource("PrivacyControlsScreen"),
            HasShowAnimation = false,
            HasHideAnimation = false,
        };

		private PrivacyControlsScreenSignals _signals;

        public override void SignalBindings()
        {
            base.SignalBindings();
			_signals = InjectionBinderCrossContext.Bind<PrivacyControlsScreenSignals>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();
        }
    }
}
#endif
