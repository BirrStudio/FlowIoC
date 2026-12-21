using System.Collections.Generic;
using Modules.DeviceDebuggerModule.Data.ValueObjects;
using Modules.DeviceDebuggerModule.Enums;
using UnityEngine;

namespace Modules.DeviceDebuggerModule.Data.UnityObjects
{
    /// <summary>
    /// How the panel is reached, how much it keeps and how often it repaints. Only this module
    /// reads it, which is why it stays in the Runtime assembly rather than in Shared; it is filed in
    /// the module's own Scriptables slot on DeviceDebuggerServiceRoot's adapter, and the Model reads
    /// it there.
    ///
    /// Every default is written once, as the field's own value: a new asset and the Model's asset-less
    /// config both start from it. A value nobody can mean - a ring of no rows, a window of no time -
    /// is read as the nearest one that works rather than failing on a device.
    /// </summary>
    [CreateAssetMenu(fileName = "CD_DeviceDebugger", menuName = "FlowIoC/DeviceDebuggerModule/Data/CD_DeviceDebugger")]
    public class CD_DeviceDebugger : ScriptableObject
    {
        private const float LEAST_SECONDS = 0.05f;
        private const float LEAST_TAP_SIZE = 44f;

        [Header("Trigger")]
        [Tooltip(
            "Button: a small translucent pill in the corner. TripleTap: an invisible zone, three taps within the window below. None: only IDeviceDebuggerService.Show and the error badge open the panel.")]
        [SerializeField]
        private DebugTrigger _trigger = DebugTrigger.Button;

        [Tooltip("Where the trigger and the error badge sit.")] [SerializeField]
        private DebugCorner _corner = DebugCorner.BottomRight;

        [Tooltip("What the Button pill reads while it is not showing the frame rate.")] [SerializeField]
        private string _triggerLabel = "FlowIoC";

        [Tooltip("Gap between the trigger and the edges of the safe area, in dp.")] [SerializeField, Min(0f)]
        private float _triggerMargin = 8f;

        [Tooltip("The TripleTap zone's width and height, in dp. It starts at the screen's own corner, not the safe area's, so the strip under a notch or a rounded corner is part of it.")]
        [SerializeField, Min(LEAST_TAP_SIZE)]
        private float _tripleTapSize = 120f;

        [Tooltip("How long three taps may take on a TripleTap zone, in seconds.")] [SerializeField, Min(LEAST_SECONDS)]
        private float _tripleTapWindowSeconds = 1f;

        [Tooltip("While the panel is closed, an error or an exception turns the corner red with the unread count; tapping it opens the Console.")]
        [SerializeField]
        private bool _showErrorBadge = true;

        [Tooltip("Draw the frame rate on the trigger while the panel is closed.")] [SerializeField]
        private bool _showFpsOnTrigger;

        [Tooltip("How often the frame rate on the trigger is redrawn, in seconds.")] [SerializeField, Min(LEAST_SECONDS)]
        private float _triggerFpsRefreshSeconds = 1f;

        [Header("Panel")]
        [Tooltip("The pages the panel shows. A build for testers can keep Options alone; the Signals page fires any Incoming signal with one tap. None reads as every page. Without the Console, the error badge is off too.")]
        [SerializeField]
        private DebugTabs _tabs = DebugTabs.All;

        [Tooltip("The tab the trigger opens on. Last opens whichever was open before. Either way an unread error opens the Console first while the Console is shown.")]
        [SerializeField]
        private DebugTab _openTab = DebugTab.Last;

        [Tooltip("The [DebugOption] categories the Options page shows, by name. Empty shows every category.")]
        [SerializeField]
        private List<string> _optionCategories = new();

        [Tooltip("The kinds of row the Console shows when it first opens. The kind buttons still change it on the device.")]
        [SerializeField]
        private DebugLogLevels _consoleLevels = DebugLogLevels.All;

        [Tooltip("How many log rows the Console keeps; the oldest go first.")] [SerializeField, Min(1)]
        private int _logCapacity = 10000;

        [Tooltip(
            "Room left at the bottom of the panel, in dp, on top of what the device reports as unsafe: the rounded corners and the gesture bar are not in the safe area, and a scrollbar drawn into them cannot be touched.")]
        [SerializeField, Min(0)]
        private int _bottomInset = 24;

        [Header("Layout")]
        [Tooltip("How the panel stands on a phone or a tablet - and in the Editor while it builds for Android or iOS, or the Device Simulator shows a phone. The default covers the screen, sized by physical size.")]
        [SerializeField]
        private DebugLayoutCVO _handheldLayout = new();

        [Tooltip("How the panel stands on a desktop, a console or a handheld PC - and in the Editor otherwise. The default covers the screen as on a phone; Left with DeviceDebuggerPanelSettings_ScreenHeight docks it beside a game that plays on, at a size a monitor can read.")]
        [SerializeField]
        private DebugLayoutCVO _desktopLayout = new();

        [Header("Stats")]
        [Tooltip("How many frame times the Stats graph keeps; 120 is two seconds at sixty frames a second.")]
        [SerializeField, Min(1)]
        private int _statsWindow = 120;

        [Tooltip("How often the Stats tab repaints while it is open, in seconds.")] [SerializeField, Min(LEAST_SECONDS)]
        private float _statsRefreshSeconds = 0.25f;

        [Tooltip("The frame time at the top of the Stats graph, in milliseconds; a longer frame is drawn at full height.")] [SerializeField, Min(1f)]
        private float _graphCeilingMs = 50f;

        public DebugTrigger Trigger => _trigger;

        public DebugCorner Corner => _corner;

        public string TriggerLabel => _triggerLabel ?? string.Empty;

        public float TriggerMargin => Mathf.Max(0f, _triggerMargin);

        public float TripleTapWindowSeconds => Mathf.Max(LEAST_SECONDS, _tripleTapWindowSeconds);

        public float TripleTapSize => Mathf.Max(LEAST_TAP_SIZE, _tripleTapSize);

        public DebugLayoutCVO HandheldLayout => _handheldLayout ?? new DebugLayoutCVO();

        public DebugLayoutCVO DesktopLayout => _desktopLayout ?? new DebugLayoutCVO();

        /// <summary>The badge opens the Console, so it is off while the Console is not shown.</summary>
        public bool ShowErrorBadge => _showErrorBadge && (Tabs & DebugTabs.Console) != 0;

        public DebugTab OpenTab => _openTab;

        public DebugTabs Tabs => (_tabs & DebugTabs.All) == DebugTabs.None ? DebugTabs.All : _tabs & DebugTabs.All;

        /// <summary>The categories asked for, trimmed, blanks left out; empty means every category.</summary>
        public IReadOnlyList<string> OptionCategories
        {
            get
            {
                var categories = new List<string>();

                if (_optionCategories == null) return categories;

                foreach (string category in _optionCategories)
                {
                    if (!string.IsNullOrWhiteSpace(category)) categories.Add(category.Trim());
                }

                return categories;
            }
        }

        public DebugLogLevels ConsoleLevels => _consoleLevels & DebugLogLevels.All;

        public bool ShowFpsOnTrigger => _showFpsOnTrigger;

        public float TriggerFpsRefreshSeconds => Mathf.Max(LEAST_SECONDS, _triggerFpsRefreshSeconds);

        public int LogCapacity => Mathf.Max(1, _logCapacity);

        public int BottomInset => Mathf.Max(0, _bottomInset);

        public int StatsWindow => Mathf.Max(1, _statsWindow);

        public float StatsRefreshSeconds => Mathf.Max(LEAST_SECONDS, _statsRefreshSeconds);

        public float GraphCeilingMs => Mathf.Max(1f, _graphCeilingMs);
    }
}