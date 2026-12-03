using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.RemoteConfigModule.Enums;
using Modules.RemoteConfigModule.Models;

namespace Modules.RemoteConfigModule.Controllers
{
    /// <summary>Answers FetchNow's caller once the new values are active: true when the fetch succeeded.</summary>
    internal class ReportFetchDoneCommand : Command
    {
        [Inject] private IRemoteConfigModel _model { get; set; }

        [SignalParam] private Action<bool> _done { get; set; }

        public override void Execute()
        {
            if (_done == null)
                return;

            try
            {
                _done(_model.Status.LastResult == RemoteConfigFetchResult.Succeeded);
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"FetchNow - the callback threw: {exception}");
            }
        }
    }
}
