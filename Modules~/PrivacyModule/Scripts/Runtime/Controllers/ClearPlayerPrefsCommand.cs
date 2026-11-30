using FlowIoC.BaseModule.Controller;
using FlowIoC.ConsoleModule;
using UnityEngine;

namespace Modules.PrivacyModule.Controllers
{
    /// <summary>
    /// Deletes every PlayerPrefs key, as a fresh install has none: modules such as Audio and Haptic
    /// keep the music, sound and vibration choices there and come back on their defaults once the
    /// scene is reloaded. The delete-pending flag goes with them, so this step runs only once every
    /// other deletion step is done. In the Editor this clears the project's PlayerPrefs on this
    /// machine, as the Local Save panel's Clear PlayerPrefs does.
    /// </summary>
    internal class ClearPlayerPrefsCommand : Command
    {
        public override void Execute()
        {
            FlowLogger.Log("Execute - ClearPlayerPrefsCommand");
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }
    }
}
