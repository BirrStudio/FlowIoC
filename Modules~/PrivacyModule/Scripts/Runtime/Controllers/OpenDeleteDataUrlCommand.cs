using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.PrivacyModule.Models;
using UnityEngine;

namespace Modules.PrivacyModule.Controllers
{
    /// <summary>Opens the delete-data web page in the device's browser: CD_Privacy.DeleteDataUrl.</summary>
    internal class OpenDeleteDataUrlCommand : Command
    {
        [Inject] private IPrivacyModel _model { get; set; }

        public override void Execute()
        {
            string url = _model.DeleteDataUrl;

            if (string.IsNullOrEmpty(url))
            {
                FlowLogger.LogWarning("OpenDeleteDataUrlCommand - CD_Privacy has no Delete Data Url, so the web request link opens nothing.");
                return;
            }

            FlowLogger.Log($"Execute - OpenDeleteDataUrlCommand | {url}");
            Application.OpenURL(url);
        }
    }
}
