using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AttributionModule.Models;

namespace Modules.AttributionModule.Controllers
{
    /// <summary>
    /// "Delete my data". From here on nothing is sent this session; what was queued goes, because
    /// it was tracked for the device being forgotten. A plugged provider is told at once, whatever its
    /// state - so the forget reaches the SDK this launch even if it is never started this session -
    /// and one plugged later as it plugs, before anything else. A second call is a plain log.
    /// </summary>
    internal class ForgetDeviceCommand : Command
    {
        [Inject] private IAttributionModel _model { get; set; }

        public override void Execute()
        {
            if (_model.IsForgotten)
            {
                FlowLogger.Log("ForgetDevice - already forgotten this session.");
                return;
            }

            _model.MarkForgotten();
            int dropped = _model.ClearPending();
            FlowLogger.Log($"ForgetDevice - nothing more is sent this session; {dropped} queued send(s) dropped.");

            if (_model.Provider == null)
                return;

            try
            {
                _model.Provider.ForgetDevice();
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"ForgetDevice - '{_model.Provider.Name}' threw: {exception.Message}");
            }
        }
    }
}
