using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using FlowIoC.ScreenModule.Data;
using FlowIoC.ScreenModule.Model.Registry;
using FlowIoC.ScreenModule.Model.Runtime;
using UnityEngine;

namespace FlowIoC.ScreenModule.Service.Sub
{
    /// <summary>
    /// Takes every manager's screens off the stage and puts them back, closing none. Hide makes each
    /// manager's canvas see-through and deaf to clicks: the screens on it stay open and run on, and
    /// a screen that opens meanwhile is hidden with them. Show puts each canvas back as it was.
    /// Hide.AllScreens closes the screens instead, and only the flows that opened them can open them
    /// again with their data; the stage is for a look under the screens - a screenshot without the
    /// HUD, the world behind a menu - that ends with everything where it was.
    /// </summary>
    public class StageSubService
    {
        [Inject] private IScreenRegistryModel _registry { get; set; }
        [Inject] private IScreenRuntimeModel _runtimeModel { get; set; }

        public bool IsHidden => _runtimeModel.IsStageHidden;

        public void Hide()
        {
            if (_runtimeModel.IsStageHidden) return;

            FlowLogger.Log(SystemLogType.Screen, "[ScreenService.Stage.Hide]");
            _runtimeModel.SetStageHidden(true);

            foreach (ScreenManagerVO manager in _registry.GetAllScreenManagers())
                HideManager(manager);
        }

        public void Show()
        {
            if (!_runtimeModel.IsStageHidden) return;

            FlowLogger.Log(SystemLogType.Screen, "[ScreenService.Stage.Show]");
            _runtimeModel.SetStageHidden(false);

            foreach (ScreenManagerVO manager in _registry.GetAllScreenManagers())
                ShowManager(manager);
        }

        /// <summary>
        /// Takes one manager off the stage through a CanvasGroup on its object - the manager's own, or
        /// one added the first time - and keeps what the group had for Show. A group also holds the
        /// canvases nested under it, such as a layer given a canvas of its own. A manager whose object
        /// is gone, or that is hidden already, is passed over.
        /// </summary>
        internal void HideManager(ScreenManagerVO manager)
        {
            if (manager.Root == null || manager.StageGroup != null) return;

            if (!manager.Root.TryGetComponent(out CanvasGroup group))
                group = manager.Root.gameObject.AddComponent<CanvasGroup>();

            manager.StageGroup = group;
            manager.ShownAlpha = group.alpha;
            manager.ShownInteractable = group.interactable;
            manager.ShownBlocksRaycasts = group.blocksRaycasts;

            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
        }

        private void ShowManager(ScreenManagerVO manager)
        {
            CanvasGroup group = manager.StageGroup;
            manager.StageGroup = null;

            if (group == null) return;

            group.alpha = manager.ShownAlpha;
            group.interactable = manager.ShownInteractable;
            group.blocksRaycasts = manager.ShownBlocksRaycasts;
        }
    }
}
