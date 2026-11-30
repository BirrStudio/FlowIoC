#if UNITY_EDITOR
using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using FlowIoC.ScreenModule.Service;
using Modules.PrivacyModule.PrivacyTestModule.PrivacyControlsScreenModule.ViewsMediators;

namespace Modules.PrivacyModule.PrivacyTestModule.Controllers
{
    /// <summary>Opens the sample's buttons once the scene is up.</summary>
    internal class OpenPrivacyControlsCommand : Command
    {
        [Inject] private IScreenService _screenService { get; set; }

        public override async void Execute()
        {
            Retain();

            try
            {
                var screen = await _screenService.Open<PrivacyControlsScreenView>().Show<PrivacyControlsScreenView>();

                if (screen == null)
                {
                    FlowLogger.LogError("OpenPrivacyControlsCommand - the controls screen did not open.");
                    Stop();
                    return;
                }

                Release();
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"OpenPrivacyControlsCommand threw while opening the controls screen: {exception}");
                Stop();
            }
        }
    }
}
#endif
