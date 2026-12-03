using System;
using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.RemoteConfigModule.Models;
using Modules.RemoteConfigModule.Services;

namespace Modules.RemoteConfigModule.Controllers
{
    /// <summary>
    /// Brings the provider's SDK up and holds the launch sequence until it answers, so the values
    /// activated on an earlier launch are readable before anything is fetched. No plug: nothing
    /// to wait for.
    /// </summary>
    [LongRetain(30)]
    internal class InitializeProviderCommand : Command
    {
        [Inject] private IRemoteConfigModel _model { get; set; }

        public override void Execute()
        {
            IRemoteConfigModel model = _model;
            IRemoteConfigProvider provider = model.Provider;

            if (provider == null)
            {
                FlowLogger.Log("Initialize - no provider is plugged; the values are the editor values, if any.");
                return;
            }

            Retain();
            FlowLogger.Log($"Initialize - {provider.Name}");
            bool answered = false;

            try
            {
                provider.Initialize(ready =>
                {
                    if (answered) return;
                    answered = true;

                    // A provider unplugged while it came up must not mark its successor ready.
                    if (model.Provider == provider)
                        model.SetProviderReady(ready);

                    Release();
                });
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"Initialize - '{provider.Name}' threw: {exception.Message}");

                if (answered) return;
                answered = true;

                if (model.Provider == provider)
                    model.SetProviderReady(false);

                Release();
            }
        }
    }
}
