using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.AttributionModule.Models;

namespace Modules.AttributionModule.Controllers
{
    /// <summary>
    /// Launch's one decision: start now, or wait for the game's IAttributionService.Initialize.
    /// Off in CD_Attribution means a consent flow comes first, and the sequence stops here.
    /// </summary>
    internal class RequestInitializeOnLaunchCommand : Command
    {
        [Inject] private IAttributionModel _model { get; set; }

        public override void Execute()
        {
            Retain();

            if (!_model.Settings.InitializeOnLaunch)
            {
                FlowLogger.Log("Initialize - waiting for IAttributionService.Initialize (CD_Attribution.InitializeOnLaunch is off).");
                Stop();
                return;
            }

            _model.RequestInitialize();
            Release();
        }
    }
}
