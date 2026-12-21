using System;
using System.Collections.Generic;
using FlowIoC.ScreenModule.Layer;
using UnityEngine;

namespace FlowIoC.ScreenModule.Data
{
    [Serializable]
    internal class ScreenManagerVO
    {
        public int ManagerID;
        public List<ScreenLayer> ScreenLayerList = new();

        /// <summary>The manager's own object, which holds its canvas; the manager sets it as it wakes.</summary>
        [NonSerialized] public Transform Root;

        /// <summary>
        /// While the stage is hidden: the canvas group on Root it hides with - the manager's own, or one added for it -
        /// and the values Show gives back.
        /// </summary>
        [NonSerialized] public CanvasGroup StageGroup;

        [NonSerialized] public float ShownAlpha;
        [NonSerialized] public bool ShownInteractable;
        [NonSerialized] public bool ShownBlocksRaycasts;
    }
}