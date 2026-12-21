using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.DeviceDebuggerModule.Models;

namespace Modules.DeviceDebuggerModule.Controllers
{
    /// <summary>
    /// Picks the config's layout for the device the game runs on: the handheld one on a phone or a
    /// tablet, the desktop one on a desktop, a console or a handheld PC. The Editor counts as a
    /// handheld while it builds for Android or iOS, or while the Device Simulator shows a phone, so
    /// a mobile game looks in Play the way it does on its device.
    /// </summary>
    internal class ChooseLayoutCommand : Command
    {
        [Inject] private IDeviceDebuggerModel _model { get; set; }

        public override void Execute() =>
            _model.SetLayout(IsHandheld() ? _model.Config.HandheldLayout : _model.Config.DesktopLayout);

        private static bool IsHandheld()
        {
#if UNITY_EDITOR && (UNITY_ANDROID || UNITY_IOS)
            return true;
#else
            return UnityEngine.Device.Application.isMobilePlatform;
#endif
        }
    }
}
