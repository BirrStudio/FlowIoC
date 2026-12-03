using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.RemoteConfigModule.Models;
using Modules.RemoteConfigModule.Services;

namespace Modules.RemoteConfigModule.Controllers
{
    /// <summary>
    /// One provider, because one backend answers a game's keys. A second plug is refused with an
    /// error naming both, and the first stays; the fix is one entry on RemoteConfigServiceRoot.
    /// </summary>
    internal class PlugProviderCommand : Command
    {
        [Inject] private IRemoteConfigModel _model { get; set; }

        [SignalParam] private IRemoteConfigProvider _provider { get; set; }

        public override void Execute()
        {
            if (_provider == null)
            {
                FlowLogger.LogError("Plug - a null provider was handed in; nothing plugged.");
                return;
            }

            if (_model.Provider != null)
            {
                FlowLogger.LogError(
                    $"Plug - '{_model.Provider.Name}' is already plugged; '{_provider.Name}' refused. One backend per game: list one plug on RemoteConfigServiceRoot.");
                return;
            }

            _model.Plug(_provider);
            FlowLogger.Log($"Plug - {_provider.Name}");
        }
    }
}
