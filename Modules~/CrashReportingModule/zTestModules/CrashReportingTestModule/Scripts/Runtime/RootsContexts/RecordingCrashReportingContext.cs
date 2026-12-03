#if UNITY_EDITOR

using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Contexts;
using FlowIoC.ConsoleModule;
using Modules.CrashReportingModule.CrashReportingTestModule.Services;
using Modules.CrashReportingModule.Services;

namespace Modules.CrashReportingModule.CrashReportingTestModule.RootsContexts
{
    /// <summary>
    /// The test scene's plug, listed on CrashReportingServiceRoot the way a real plug is. The
    /// provider is bound across contexts as well, which a real plug never does: the test Root's
    /// buttons answer its held callback and its label reads what it recorded.
    /// </summary>
    [AllowAsSubContext]
    public class RecordingCrashReportingContext : Context
    {
        private ICrashReportingService _crashReporting;
        private RecordingCrashReportingProvider _provider;

        public override void InjectionBindings()
        {
            base.InjectionBindings();

            _provider = InjectionBinderCrossContext.Bind<RecordingCrashReportingProvider>();
        }

        public override void Setup()
        {
            base.Setup();

            _crashReporting = InjectionBinderCrossContext.GetInstance<ICrashReportingService>();

            if (_crashReporting == null)
            {
                FlowLogger.LogError("Setup - ICrashReportingService is not bound: list this context on CrashReportingServiceRoot.");
                return;
            }

            _crashReporting.Plug(_provider);
        }

        public override void DestroyContext()
        {
            if (_provider != null)
                _crashReporting?.Unplug(_provider);

            base.DestroyContext();
        }
    }
}

#endif
