#if UNITY_EDITOR
using FlowIoC.BaseModule.Connectors;
using FlowIoC.ScreenModule.RootsContexts;
using Modules.PrivacyModule.DeleteDataScreenModule.Signals;
using Modules.PrivacyModule.PrivacyTestModule.Controllers;
using Modules.PrivacyModule.PrivacyTestModule.PrivacyControlsScreenModule.Signals;
using Modules.PrivacyModule.PrivacyTestModule.Signals;
using Modules.PrivacyModule.Signals;

namespace Modules.PrivacyModule.PrivacyTestModule.RootsContexts
{
    /// <summary>
    /// Privacy's sample: two buttons on a test screen stand in for a game's settings screen, and
    /// this context does what the game's own Connector would - the buttons open Delete my data and
    /// ask Privacy for Your Privacy Choices. Everything else - the screens' answers, consent, the
    /// SDK hand-over - is the Publishing Connector's, whose Root stands in the scene.
    /// The ScreenManager hangs under this Root, so the context is a BaseScreenContext, which
    /// mediates it.
    /// </summary>
    public class PrivacyTestContext : BaseScreenContext
    {
        private const string GROUP = nameof(PrivacyTestContext);

        private PrivacyTestInternalSignals _internalSignals;

        public override void SignalBindings()
        {
            base.SignalBindings();
            _internalSignals = InjectionBinder.Bind<PrivacyTestInternalSignals>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();
            CommandBinder.Bind(_internalSignals.OpenControls).ToSequence<OpenPrivacyControlsCommand>();
        }

        public override void Setup()
        {
            base.Setup();

            var controls = InjectionBinderCrossContext.GetInstance<PrivacyControlsScreenSignals>();
            var deleteData = InjectionBinderCrossContext.GetInstance<DeleteDataScreenSignals>();
            var privacy = InjectionBinderCrossContext.GetInstance<PrivacySignals>();

            controls.Outgoing.DeleteMyDataClicked.Connect(deleteData.Incoming.OpenDeleteDataScreen, GROUP);
            controls.Outgoing.PrivacyChoicesClicked.Connect(privacy.Incoming.OpenPrivacyChoices, GROUP);
        }

        public override void Launch()
        {
            base.Launch();
            _internalSignals.OpenControls.Dispatch();
        }

        public override void DestroyContext()
        {
            SignalConnector.DisconnectGroup(GROUP);
            base.DestroyContext();
        }
    }
}
#endif
