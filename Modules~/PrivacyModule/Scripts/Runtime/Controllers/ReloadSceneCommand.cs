using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.PrivacyModule.Models;
using UnityEngine.SceneManagement;

namespace Modules.PrivacyModule.Controllers
{
    /// <summary>
    /// The last step of a deletion: the scene CD_Privacy names, or the one at build index 0, is
    /// loaded in single mode, so every module, pool, screen and RD_ asset is rebuilt as on a first
    /// launch rather than refreshed in place. Never "the active scene": a game that loads its levels
    /// additively would reload a level and keep the boot that read the deleted save.
    /// </summary>
    internal class ReloadSceneCommand : Command
    {
        [Inject] private IPrivacyModel _model { get; set; }

        public override void Execute()
        {
            string scene = _model.ReloadSceneName;

            if (string.IsNullOrEmpty(scene))
            {
                FlowLogger.Log("Execute - ReloadSceneCommand | build index 0");
                SceneManager.LoadScene(0, LoadSceneMode.Single);
                return;
            }

            FlowLogger.Log($"Execute - ReloadSceneCommand | {scene}");
            SceneManager.LoadScene(scene, LoadSceneMode.Single);
        }
    }
}
