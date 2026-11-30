using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using FlowIoC.ScreenModule.Service;
using Modules.PrivacyModule.DeleteDataScreenModule.ViewsMediators;

namespace Modules.PrivacyModule.DeleteDataScreenModule.Controllers
{
    /// <summary>
    /// Opens the Delete my data confirmation. It has nothing to fill. A press while the screen is
    /// already up is let go rather than reported.
    /// </summary>
    internal class OpenDeleteDataScreenCommand : Command
    {
        [Inject] private IScreenService _screenService { get; set; }

        /// <summary>Three ways out, and every one of them resolves the retain: opened, came back null, threw.</summary>
        public override async void Execute()
        {
            if (_screenService.Check.IsScreenActive<DeleteDataScreenView>())
            {
                FlowLogger.Log("Execute - OpenDeleteDataScreenCommand | already open, the press is let go");
                return;
            }

            Retain();

            FlowLogger.Log("Execute - OpenDeleteDataScreenCommand");

            try
            {
                DeleteDataScreenView screen = await _screenService.Open<DeleteDataScreenView>().Show<DeleteDataScreenView>();

                if (screen == null)
                {
                    FlowLogger.LogError("OpenDeleteDataScreenCommand - the screen did not open.");
                    Stop();
                    return;
                }

                Release();
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"OpenDeleteDataScreenCommand threw: {exception}");
                Stop();
            }
        }
    }
}
