using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.DeviceDebuggerModule.Models;

namespace Modules.DeviceDebuggerModule.Controllers
{
    /// <summary>
    /// The keyboard's focus went into one of the panel's text inputs, or left it: the Model keeps
    /// it for IDeviceDebuggerService.IsTyping, which a game reads before it takes a key.
    /// </summary>
    internal class SetTypingCommand : Command
    {
        [Inject] private IDeviceDebuggerModel _model { get; set; }
        [SignalParam] private bool _typing { get; set; }

        public override void Execute() => _model.SetTyping(_typing);
    }
}
