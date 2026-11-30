using FlowIoC.ScreenModule.Data;
using FlowIoC.ScreenModule.Enums;
using FlowIoC.ScreenModule.RootsContexts;
using Modules.PrivacyModule.DeleteDataScreenModule.Controllers;
using Modules.PrivacyModule.DeleteDataScreenModule.Signals;
using Modules.PrivacyModule.DeleteDataScreenModule.ViewsMediators;

namespace Modules.PrivacyModule.DeleteDataScreenModule.RootsContexts
{
    public class DeleteDataScreenContext : ScreenSubContext<DeleteDataScreenView, DeleteDataScreenMediator>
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
            Load = ScreenLoadCVO.Addressable("DeleteDataScreen"),
            HasShowAnimation = false,
            HasHideAnimation = false,
        };

        private DeleteDataScreenSignals _signals;

        public override void SignalBindings()
        {
            base.SignalBindings();
            _signals = InjectionBinderCrossContext.Bind<DeleteDataScreenSignals>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();
            CommandBinder.Bind(_signals.Incoming.OpenDeleteDataScreen).ToSequence<OpenDeleteDataScreenCommand>();
        }
    }
}
