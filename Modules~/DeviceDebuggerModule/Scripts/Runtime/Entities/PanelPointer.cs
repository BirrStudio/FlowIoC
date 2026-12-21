using UnityEngine;
using UnityEngine.UIElements;

namespace Modules.DeviceDebuggerModule.Entities
{
    /// <summary>
    /// Whether a point on the screen is over anything of the panel, for a game that plays on under
    /// it or beside it. Read from the panel's UIDocument; a document that is gone or switched off -
    /// a release build destroys the panel - answers no.
    /// </summary>
    public class PanelPointer
    {
        /// <summary>
        /// Whether the point - pixels from the bottom left, the way Input System pointers and
        /// Input.mousePosition give it - lands on a picked element of the panel: the open panel, a
        /// list one of its rows opened, the drawn trigger or the badge. An invisible TripleTap zone
        /// catches nothing, so it is not under the point either.
        /// </summary>
        public bool IsOver(UIDocument document, Vector2 screenPosition)
        {
            IPanel panel = document != null && document.isActiveAndEnabled ? document.rootVisualElement?.panel : null;

            if (panel == null) return false;

            Vector2 point = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(screenPosition.x, Screen.height - screenPosition.y));

            return panel.Pick(point) != null;
        }
    }
}
