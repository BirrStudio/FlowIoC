using System;
using Modules.DeviceDebuggerModule.Enums;
using UnityEngine;
using UnityEngine.UIElements;

namespace Modules.DeviceDebuggerModule.Data.ValueObjects
{
    /// <summary>
    /// How the panel stands on one kind of device: covering the screen or docked to an edge, how
    /// wide, and the panel settings it draws with. CD_DeviceDebugger keeps one for phones and
    /// tablets and one for desktops and consoles, so a game that ships on both brings both.
    /// </summary>
    [Serializable]
    public class DebugLayoutCVO
    {
        private const float LEAST_WIDTH = 160f;

        [Tooltip("FullScreen covers the game. Left and Right dock the open panel to that edge, so the game plays on beside it.")]
        public DebugDock Dock = DebugDock.FullScreen;

        [Tooltip("The docked panel's width, in panel units: dp under the shipped panel settings, pixels of a 1080-high screen under DeviceDebuggerPanelSettings_ScreenHeight. A screen narrower than this gets the whole width.")]
        [Min(LEAST_WIDTH)]
        public float Width = 440f;

        [Tooltip("The panel settings the panel draws with here. Empty keeps the UIDocument's own: the shipped DeviceDebuggerPanelSettings sizes the panel by physical size, the way a phone wants it, and DeviceDebuggerPanelSettings_ScreenHeight by the screen's height, which a monitor or a TV wants.")]
        public PanelSettings PanelSettings;

        public float DockWidth => Mathf.Max(LEAST_WIDTH, Width);
    }
}
