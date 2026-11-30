using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using FlowIoC.ScreenModule.Service;
using Modules.PrivacyModule.PrivacyChoicesScreenModule.ViewsMediators;

namespace Modules.PrivacyModule.PrivacyChoicesScreenModule.Controllers
{
    /// <summary>
    /// Opens Your Privacy Choices showing the choice it was handed - the saved one, which Privacy
    /// sends with the request. A press while the screen is already up is let go rather than reported.
    /// </summary>
    internal class OpenPrivacyChoicesScreenCommand : Command
    {
        [Inject] private IScreenService _screenService { get; set; }

        [SignalParam] private bool _doNotSell { get; set; }

        /// <summary>Three ways out, and every one of them resolves the retain: opened, came back null, threw.</summary>
        public override async void Execute()
        {
            if (_screenService.Check.IsScreenActive<PrivacyChoicesScreenView>())
            {
                FlowLogger.Log("Execute - OpenPrivacyChoicesScreenCommand | already open, the press is let go");
                return;
            }

            // Read before the await: a pooled Command holds none of its injections after its step ends.
            bool doNotSell = _doNotSell;

            Retain();

            FlowLogger.Log($"Execute - OpenPrivacyChoicesScreenCommand | do not sell {doNotSell}");

            try
            {
                PrivacyChoicesScreenView screen = await _screenService.Open<PrivacyChoicesScreenView>().Show<PrivacyChoicesScreenView>();

                if (screen == null)
                {
                    FlowLogger.LogError("OpenPrivacyChoicesScreenCommand - the screen did not open.");
                    Stop();
                    return;
                }

                screen.SetDoNotSell(doNotSell);
                Release();
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"OpenPrivacyChoicesScreenCommand threw: {exception}");
                Stop();
            }
        }
    }
}
