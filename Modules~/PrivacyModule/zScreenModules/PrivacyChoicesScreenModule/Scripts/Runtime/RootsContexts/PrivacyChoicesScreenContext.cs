using FlowIoC.ScreenModule.Data;
using FlowIoC.ScreenModule.Enums;
using FlowIoC.ScreenModule.RootsContexts;
using Modules.PrivacyModule.PrivacyChoicesScreenModule.Controllers;
using Modules.PrivacyModule.PrivacyChoicesScreenModule.Signals;
using Modules.PrivacyModule.PrivacyChoicesScreenModule.ViewsMediators;

namespace Modules.PrivacyModule.PrivacyChoicesScreenModule.RootsContexts
{
    public class PrivacyChoicesScreenContext : ScreenSubContext<PrivacyChoicesScreenView, PrivacyChoicesScreenMediator>
    {
        /// <summary>
        /// Layer 8, one under the loading screen's 9 and over the layers a game's own screens and
        /// popups usually take, so a settings popup stays open under it and Cancel leaves it there.
        /// The Root that lists this context may override the layer.
        /// </summary>
        protected override ScreenCVO Screen => new()
        {
            ManagerId = 0,
            Layer = 8,
            Tag = ScreenTag.Default,
            Load = ScreenLoadCVO.Addressable("PrivacyChoicesScreen"),
            HasShowAnimation = false,
            HasHideAnimation = false,
        };

        private PrivacyChoicesScreenSignals _signals;

        public override void SignalBindings()
        {
            base.SignalBindings();
            _signals = InjectionBinderCrossContext.Bind<PrivacyChoicesScreenSignals>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();
            CommandBinder.Bind(_signals.Incoming.OpenPrivacyChoicesScreen).ToSequence<OpenPrivacyChoicesScreenCommand>();
        }
    }
}
