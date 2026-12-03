using System;
using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.CrashReportingModule.Models;
using Modules.CrashReportingModule.Services;

namespace Modules.CrashReportingModule.Controllers
{
    /// <summary>
    /// Brings the provider up and holds the module's own sequence until it answers, ready or not.
    /// Nothing else waits on it: the game boots beside it and reports queue meanwhile.
    /// </summary>
    [LongRetain(60)]
    internal class InitializeCrashReportingCommand : Command
    {
        [Inject] private ICrashReportingModel _model { get; set; }

        public override void Execute()
        {
            Retain();

            ICrashReportingModel model = _model;
            ICrashReportingProvider provider = model.Provider;
            model.MarkLaunched();

            try
            {
                provider.Initialize(ready =>
                {
                    if (ready)
                        model.MarkReady();
                    else
                        model.MarkFailed();

                    Release();
                });
            }
            catch (Exception exception)
            {
                FlowLogger.LogWarning($"Execute - InitializeCrashReportingCommand | '{provider.Name}' threw on start: {exception.Message}");
                model.MarkFailed();
                Release();
            }
        }
    }
}
