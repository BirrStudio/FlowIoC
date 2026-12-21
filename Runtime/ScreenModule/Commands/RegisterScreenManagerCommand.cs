using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ScreenModule.Data;
using FlowIoC.ScreenModule.Model.Registry;
using FlowIoC.ScreenModule.Service.Sub;

namespace FlowIoC.ScreenModule.Commands
{
    /// <summary>
    /// Registers a manager as its mediator registers. One that comes in while the stage is hidden - a scene with a
    /// canvas of its own loaded meanwhile - is hidden with the rest.
    /// </summary>
    internal class RegisterScreenManagerCommand : Command
    {
        [Inject] private IScreenRegistryModel _registry { get; set; }
        [Inject] private StageSubService _stage { get; set; }
        [SignalParam] private ScreenManagerVO _manager { get; set; }

        public override void Execute()
        {
            if (_registry.RegisterScreenManager(_manager) && _stage.IsHidden)
                _stage.HideManager(_manager);
        }
    }
}