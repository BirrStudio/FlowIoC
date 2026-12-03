using FlowIoC.BaseModule.Contexts;
using Modules.FirebaseInitModule.Controllers;
using Modules.FirebaseInitModule.Models;
using Modules.FirebaseInitModule.Services;
using Modules.FirebaseInitModule.Signals;

namespace Modules.FirebaseInitModule.RootsContexts
{
    public class FirebaseInitServiceContext : Context
    {
        private FirebaseInitInternalSignals _internalSignals;

        public override void SignalBindings()
        {
            base.SignalBindings();

            _internalSignals = InjectionBinder.Bind<FirebaseInitInternalSignals>();
        }

        public override void InjectionBindings()
        {
            base.InjectionBindings();

            InjectionBinder.Bind<IFirebaseInitModel, FirebaseInitModel>();

#if FLOWIOC_FIREBASE_APP
            InjectionBinder.Bind<IFirebaseDependencyCheck, FirebaseDependencyCheck>();
#else
            InjectionBinder.Bind<IFirebaseDependencyCheck, MissingFirebaseDependencyCheck>();
#endif

            // The one type other modules reference directly, which is what makes this a Service.
            InjectionBinderCrossContext.Bind<IFirebaseInitService, FirebaseInitService>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();

            CommandBinder.Bind(_internalSignals.Check).ToSequence<CheckFirebaseCommand>();
        }

        public override void Launch()
        {
            base.Launch();

            // Started in Launch, after every Setup, so a plug that asked in its Setup is already held.
            _internalSignals.Check.Dispatch();
        }
    }
}
