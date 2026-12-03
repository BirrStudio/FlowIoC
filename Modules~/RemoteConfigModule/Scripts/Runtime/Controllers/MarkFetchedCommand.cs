using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.RemoteConfigModule.Models;

namespace Modules.RemoteConfigModule.Controllers
{
    /// <summary>The launch fetch has ended, whatever its outcome; WaitUntilFetched carries on.</summary>
    internal class MarkFetchedCommand : Command
    {
        [Inject] private IRemoteConfigModel _model { get; set; }

        public override void Execute() => _model.MarkFetched();
    }
}
