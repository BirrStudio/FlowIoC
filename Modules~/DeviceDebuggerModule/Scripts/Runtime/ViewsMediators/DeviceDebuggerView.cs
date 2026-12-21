using System;
using System.Collections.Generic;
using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.BaseModule.ViewsMediators.View;
using FlowIoC.ConsoleModule;
using Modules.DeviceDebuggerModule.Data.UnityObjects;
using Modules.DeviceDebuggerModule.Data.ValueObjects;
using Modules.DeviceDebuggerModule.Entities;
using Modules.DeviceDebuggerModule.Enums;
using UnityEngine;
using UnityEngine.UIElements;

namespace Modules.DeviceDebuggerModule.ViewsMediators
{
    /// <summary>
    /// The panel's UIDocument and raw input: the corner trigger, the tab bar, the five pages
    /// through their painters, and the safe area. It raises what the tester did and paints what
    /// it is handed; which tab opens, what a tap means, what a value becomes - none of that is
    /// decided here. It sits on a child of the Root, authored inactive, and comes on at Setup.
    /// </summary>
    [RequireComponent(typeof(ViewInjector))]
    [RequireComponent(typeof(UIDocument))]
    public class DeviceDebuggerView : MonoBehaviour, IView
    {
        private const string CORNER_CLASS_PREFIX = "dd-corner-";
        private const string TAB_ON_CLASS = "dd-tab-on";
        private const string TRIGGER_TAP_CLASS = "dd-trigger-tap";
        private const string BADGE_ON_CLASS = "dd-badge-on";

        [SerializeField] private UIDocument _document;

        public bool IsRegistered { get; set; }

        public event Action OnTriggerTapped;
        public event Action OnCloseTapped;
        public event Action<DebugTab> OnTabSelected;
        public event Action<DebugOptionVO, string> OnOptionActivated;
        public event Action<DebugSignalVO, string> OnSignalFired;
        public event Action OnFilterChanged;
        public event Action OnClearTapped;
        public event Action OnCopyLogsTapped;
        public event Action<ConsoleLog> OnCopyDetailTapped;
        public event Action OnCopyInfoTapped;
        public event Action<ConsoleLog> OnLogSelected;
        public event Action<bool> OnTypingChanged;
        public event Action<float> OnTick;

        private VisualElement _root;
        private VisualElement _trigger;
        private Label _triggerLabel;
        private Label _badge;
        private VisualElement _panel;
        private readonly Dictionary<DebugTab, Button> _tabs = new();
        private readonly Dictionary<DebugTab, VisualElement> _pages = new();

        private ConsoleTabPainter _console;
        private OptionsTabPainter _options;
        private SignalsTabPainter _signals;
        private StatsTabPainter _stats;
        private InfoTabPainter _info;
        private PressFeedback _pressFeedback;


        private DebugTrigger _triggerKind = DebugTrigger.Button;
        private DebugCorner _corner = DebugCorner.BottomRight;
        private float _bottomInset;
        private float _triggerMargin;
        private float _tripleTapWindowSeconds;
        private float _tripleTapSize;
        private string _triggerLabelText = string.Empty;
        private bool _badgeEnabled = true;
        private bool _badgeShowing;
        private Rect _appliedSafeArea = new(-1f, -1f, 0f, 0f);
        private readonly TripleTapCounter _tapCounter = new();
        private readonly ScreenPresses _presses = new();
        private IPanel _watchedPanel;
        private bool _typing;
        private bool _built;

        /// <summary>What the Console shows; the painter owns it, the mediator reads it.</summary>
        public LogFilterVO Filter => _console?.Filter;

        /// <summary>
        /// The tree is queried on enable, but a UIDocument that has not attached yet answers with no
        /// root; then the first Update builds it, and the mediator paints once this turns true.
        /// </summary>
        public bool IsBuilt => _built;

        private void OnEnable()
        {
            if (_document == null) _document = GetComponent<UIDocument>();

            Build();
        }

        private void OnDisable()
        {
            StopWatchingPanel();

            if (!_built) return;

            _trigger.UnregisterCallback<PointerUpEvent>(TriggerPressed);
            _root.UnregisterCallback<GeometryChangedEvent>(GeometryChanged);
            _pressFeedback.Detach();
            _built = false;
        }

        private void Update()
        {
            if (!_built) Build();

            if (_built && _appliedSafeArea != Screen.safeArea) ApplySafeArea();

            if (_built) CountZoneTaps();

            if (_built) WatchPanel();

            OnTick?.Invoke(Time.unscaledDeltaTime);
        }

        // ======================== Painting ========================

        public void ApplyConfig(CD_DeviceDebugger config)
        {
            if (!_built || config == null) return;

            _triggerKind = config.Trigger;
            _badgeEnabled = config.ShowErrorBadge;
            _corner = config.Corner;
            _bottomInset = config.BottomInset;
            _triggerMargin = config.TriggerMargin;
            _tripleTapWindowSeconds = config.TripleTapWindowSeconds;
            _tripleTapSize = config.TripleTapSize;
            _triggerLabelText = config.TriggerLabel;
            _stats?.SetGraphCeiling(config.GraphCeilingMs);
            _console?.SetLevels(config.ConsoleLevels);

            foreach (KeyValuePair<DebugTab, Button> button in _tabs)
                button.Value.style.display = (config.Tabs & TabsOf(button.Key)) != 0 ? DisplayStyle.Flex : DisplayStyle.None;

            foreach (DebugCorner corner in Enum.GetValues(typeof(DebugCorner)))
                _trigger.EnableInClassList(CORNER_CLASS_PREFIX + corner.ToString().ToLowerInvariant(), corner == config.Corner);

            _appliedSafeArea = new Rect(-1f, -1f, 0f, 0f);
            ApplySafeArea();

            _trigger.EnableInClassList(TRIGGER_TAP_CLASS, config.Trigger == DebugTrigger.TripleTap);
            bool tapZone = config.Trigger == DebugTrigger.TripleTap;
            _trigger.style.width = tapZone ? new StyleLength(_tripleTapSize) : new StyleLength(StyleKeyword.Auto);
            _trigger.style.height = tapZone ? new StyleLength(_tripleTapSize) : new StyleLength(StyleKeyword.Auto);
            _triggerLabel.text = _triggerLabelText;
            _triggerLabel.style.display = config.Trigger == DebugTrigger.Button ? DisplayStyle.Flex : DisplayStyle.None;
            RefreshTriggerVisibility();
        }

        public void SetErrorBadge(int unread)
        {
            if (!_built) return;

            bool on = _badgeEnabled && unread > 0;

            // A TripleTap zone sits at the screen's corner and the badge inside the safe area, so
            // the trigger moves when the badge comes or goes.
            if (on != _badgeShowing) _appliedSafeArea = new Rect(-1f, -1f, 0f, 0f);

            _badgeShowing = on;
            _badge.text = unread > 99 ? "99+" : unread.ToString();
            _badge.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
            _trigger.EnableInClassList(BADGE_ON_CLASS, on);
            RefreshTriggerVisibility();
        }

        public void SetTriggerFps(float fps, bool show)
        {
            if (!_built) return;

            if (_triggerKind != DebugTrigger.Button) return;

            _triggerLabel.text = show ? fps.ToString("0") + " fps" : _triggerLabelText;
        }

        public void ShowPanel(bool open)
        {
            if (!_built) return;

            if (!open) LetGo();

            _panel.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;
            _trigger.style.display = open ? DisplayStyle.None : DisplayStyle.Flex;
            RefreshTriggerVisibility();
        }

        public void ShowTab(DebugTab tab)
        {
            if (!_built) return;

            foreach (KeyValuePair<DebugTab, VisualElement> page in _pages)
                page.Value.style.display = page.Key == tab ? DisplayStyle.Flex : DisplayStyle.None;

            foreach (KeyValuePair<DebugTab, Button> button in _tabs)
                button.Value.EnableInClassList(TAB_ON_CLASS, button.Key == tab);
        }

        public void PaintLogs(IReadOnlyList<ConsoleLog> rows, bool keepScrolledToEnd) => _console?.PaintRows(rows, keepScrolledToEnd);

        public void PaintCounts(int logs, int warnings, int errors) => _console?.PaintCounts(logs, warnings, errors);

        public void PaintChannels(IReadOnlyList<FlowLogChannel> channels) => _console?.PaintChannels(channels);

        public void PaintDetail(ConsoleLog row) => _console?.PaintDetail(row);

        public void ClearLogSelection() => _console?.ClearSelection();

        public void PaintOptions(IReadOnlyList<DebugOptionVO> options) => _options?.Paint(options);

        /// <summary>A watched signal was dispatched: the rows under its key show what it carried.</summary>
        public void ShowOptionValue(string key, object[] args) => _options?.ShowValue(key, args);

        public void PaintSignals(IReadOnlyList<DebugSignalVO> rows) => _signals?.Paint(rows);

        public void PaintStats(StatsSampleVO sample) => _stats?.Paint(sample);

        public void PaintInfo(IReadOnlyList<InfoRowVO> rows) => _info?.Paint(rows);

        // ======================== The tree ========================

        private void Build()
        {
            if (_built || _document == null) return;

            VisualElement root = _document.rootVisualElement;

            if (root == null) return;

            _root = root.Q<VisualElement>("root") ?? root;
            _trigger = root.Q<VisualElement>("trigger");
            _triggerLabel = root.Q<Label>("trigger-label");
            _badge = root.Q<Label>("error-badge");
            _panel = root.Q<VisualElement>("panel");

            if (_trigger == null || _panel == null)
            {
                FlowLogger.LogError("DeviceDebuggerPanel.uxml has no trigger or panel element, so the panel cannot be built.");
                return;
            }

            _tabs.Clear();
            _pages.Clear();
            Tab(root, DebugTab.Console, "tab-console", "page-console");
            Tab(root, DebugTab.Options, "tab-options", "page-options");
            Tab(root, DebugTab.Signals, "tab-signals", "page-signals");
            Tab(root, DebugTab.Stats, "tab-stats", "page-stats");
            Tab(root, DebugTab.Info, "tab-info", "page-info");

            root.Q<Button>("close").clicked += () => OnCloseTapped?.Invoke();
            _trigger.RegisterCallback<PointerUpEvent>(TriggerPressed);
            _root.RegisterCallback<GeometryChangedEvent>(GeometryChanged);

            _console = new ConsoleTabPainter(_pages[DebugTab.Console]);
            _console.OnFilterChanged += () => OnFilterChanged?.Invoke();
            _console.OnClearTapped += () => OnClearTapped?.Invoke();
            _console.OnCopyTapped += () => OnCopyLogsTapped?.Invoke();
            _console.OnCopyDetailTapped += row => OnCopyDetailTapped?.Invoke(row);
            _console.OnRowSelected += row => OnLogSelected?.Invoke(row);

            _options = new OptionsTabPainter((ScrollView) _pages[DebugTab.Options]);
            _options.OnActivated += (option, text) => OnOptionActivated?.Invoke(option, text);

            _signals = new SignalsTabPainter((ScrollView) _pages[DebugTab.Signals]);
            _signals.OnFired += (row, text) => OnSignalFired?.Invoke(row, text);

            _stats = new StatsTabPainter(_pages[DebugTab.Stats]);

            _info = new InfoTabPainter(_pages[DebugTab.Info]);
            _info.OnCopyTapped += () => OnCopyInfoTapped?.Invoke();

            _pressFeedback = new PressFeedback(_root);

            _panel.style.display = DisplayStyle.None;
            _badge.style.display = DisplayStyle.None;
            _built = true;
        }

        private static DebugTabs TabsOf(DebugTab tab) => tab == DebugTab.Last ? DebugTabs.None : (DebugTabs) (1 << ((int) tab - 1));

        private void Tab(VisualElement root, DebugTab tab, string buttonName, string pageName)
        {
            Button button = root.Q<Button>(buttonName);
            VisualElement page = root.Q<VisualElement>(pageName);

            if (button == null || page == null)
            {
                FlowLogger.LogError("DeviceDebuggerPanel.uxml has no " + buttonName + " or " + pageName + " element.");
                return;
            }

            button.clicked += () => OnTabSelected?.Invoke(tab);
            _tabs[tab] = button;
            _pages[tab] = page;
        }

        // ======================== Raw input ========================

        private void TriggerPressed(PointerUpEvent pointer)
        {
            pointer.StopPropagation();

            // A visible pill, or the badge on any trigger, opens on one tap. Read on the release
            // rather than the press, so the panel that appears under the finger does not take the
            // same touch as a tap of its own. A bare TripleTap zone catches nothing and never gets
            // here: its taps are counted by CountZoneTaps.
            OnTriggerTapped?.Invoke();
        }

        /// <summary>
        /// The TripleTap zone lets every press through to whatever sits under it - the game's
        /// profile button in that corner keeps working - so its taps are read from the input
        /// rather than caught, and counted against the zone's rectangle.
        /// </summary>
        private void CountZoneTaps()
        {
            if (_triggerKind != DebugTrigger.TripleTap || _badgeShowing) return;
            if (_panel.style.display == DisplayStyle.Flex) return;

            IPanel panel = _root.panel;

            if (panel == null) return;

            foreach (Vector2 press in _presses.ThisFrame())
            {
                Vector2 point = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(press.x, Screen.height - press.y));

                if (_tapCounter.Press(point, _trigger.worldBound, Time.unscaledTime, _tripleTapWindowSeconds))
                    OnTriggerTapped?.Invoke();
            }
        }

        /// <summary>
        /// Hooks the panel's tree once the panel exists, and again if UI Toolkit gives the document
        /// another: its navigation is dropped and its focus watched.
        /// </summary>
        private void WatchPanel()
        {
            IPanel panel = _root.panel;

            if (panel == _watchedPanel) return;

            StopWatchingPanel();

            if (panel == null) return;

            panel.visualTree.RegisterCallback<NavigationMoveEvent>(DropNavigation, TrickleDown.TrickleDown);
            panel.visualTree.RegisterCallback<NavigationSubmitEvent>(DropNavigation, TrickleDown.TrickleDown);
            panel.visualTree.RegisterCallback<FocusInEvent>(FocusEntered, TrickleDown.TrickleDown);
            panel.visualTree.RegisterCallback<FocusOutEvent>(FocusLeft, TrickleDown.TrickleDown);
            _watchedPanel = panel;
        }

        private void StopWatchingPanel()
        {
            if (_watchedPanel == null) return;

            _watchedPanel.visualTree.UnregisterCallback<NavigationMoveEvent>(DropNavigation, TrickleDown.TrickleDown);
            _watchedPanel.visualTree.UnregisterCallback<NavigationSubmitEvent>(DropNavigation, TrickleDown.TrickleDown);
            _watchedPanel.visualTree.UnregisterCallback<FocusInEvent>(FocusEntered, TrickleDown.TrickleDown);
            _watchedPanel.visualTree.UnregisterCallback<FocusOutEvent>(FocusLeft, TrickleDown.TrickleDown);
            _watchedPanel = null;

            // The focus events stop with the hook, so the Model hears now that nothing is typed in:
            // a panel switched off mid-word would otherwise leave IsTyping true and the game deaf.
            SetTyping(false);
        }

        /// <summary>
        /// The keyboard and the pad are the game's, which plays on under the panel or beside it. UI
        /// Toolkit would walk the rows with the arrow keys and press the last one clicked again with
        /// Enter, or with Space where the game's input binds it to submit - often its jump or dodge,
        /// so a row ran again on every jump. The panel's tree drops both kinds of
        /// navigation before any row sees them; typing into a field is not navigation and goes on.
        /// </summary>
        private void DropNavigation(EventBase navigation)
        {
            navigation.StopPropagation();
            _watchedPanel?.focusController.IgnoreEvent(navigation);
        }

        /// <summary>
        /// Watched as it trickles down, where the event still names the element that took the focus:
        /// the focus controller names a slider when its number field has it.
        /// </summary>
        private void FocusEntered(FocusInEvent focus) => SetTyping(IsTextInput(focus.target as VisualElement));

        private void FocusLeft(FocusOutEvent focus) => SetTyping(false);

        private static bool IsTextInput(VisualElement element)
        {
            for (; element != null; element = element.parent)
            {
                if (element.ClassListContains(TextInputBaseField<string>.ussClassName)) return true;
            }

            return false;
        }

        private void SetTyping(bool typing)
        {
            if (typing == _typing) return;

            _typing = typing;
            OnTypingChanged?.Invoke(typing);
        }

        /// <summary>
        /// Ends what the tester left under way as the panel closes: a list one of its rows opened,
        /// which UI Toolkit draws over the whole screen and would leave over the game, and the
        /// focus, so nothing of the panel keeps the keyboard.
        /// </summary>
        private void LetGo()
        {
            if (_root.panel?.focusController.focusedElement is not VisualElement focused) return;

            using (NavigationCancelEvent cancel = NavigationCancelEvent.GetPooled())
            {
                cancel.target = focused;
                focused.SendEvent(cancel);
            }

            focused.Blur();
        }

        /// <summary>
        /// A None trigger and a TripleTap zone are invisible and catch nothing unless the badge is
        /// showing; a Button is always drawn and caught.
        /// </summary>
        private void RefreshTriggerVisibility()
        {
            bool visible = _triggerKind == DebugTrigger.Button || _badgeShowing;
            // A TripleTap zone catches nothing; its taps are counted from the input.
            bool interactive = _triggerKind == DebugTrigger.Button || _badgeShowing;

            _trigger.style.opacity = visible ? 1f : 0f;
            _trigger.pickingMode = interactive ? PickingMode.Position : PickingMode.Ignore;
        }

        private void GeometryChanged(GeometryChangedEvent _) => ApplySafeArea();

        /// <summary>
        /// UI Toolkit knows nothing of the notch; the root is inset by the safe area, converted from
        /// screen pixels to panel units so the scale mode is honoured. Inset by its offsets rather
        /// than padded: the trigger and the panel are positioned absolutely inside it, and padding
        /// does not move an absolute child. Re-applied whenever the safe area itself changes, since
        /// a rotation is not a geometry change of the root.
        /// </summary>
        private void ApplySafeArea()
        {
            IPanel panel = _root?.panel;

            if (panel == null) return;

            Rect safe = Screen.safeArea;
            Vector2 topLeft = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(safe.xMin, Screen.height - safe.yMax));
            Vector2 bottomRight = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(safe.xMax, Screen.height - safe.yMin));
            Vector2 size = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(Screen.width, Screen.height));

            float left = Mathf.Max(0f, topLeft.x);
            float top = Mathf.Max(0f, topLeft.y);
            float right = Mathf.Max(0f, size.x - bottomRight.x);
            float bottom = Mathf.Max(0f, size.y - bottomRight.y) + _bottomInset;

            // The panel keeps the whole screen and pads its content, so the strips a notch or a
            // rounded corner takes are covered rather than left showing the game through them.
            _panel.style.paddingLeft = left;
            _panel.style.paddingTop = top;
            _panel.style.paddingRight = right;
            _panel.style.paddingBottom = bottom;

            // The pill sits in its corner, a finger's width in from the same insets. An invisible
            // TripleTap zone - unless the badge is drawn on it - starts at the screen's own corner:
            // the strip under a notch or a rounded corner is where a finger goes looking for it.
            bool atTop = _corner == DebugCorner.TopLeft || _corner == DebugCorner.TopRight;
            bool atLeft = _corner == DebugCorner.TopLeft || _corner == DebugCorner.BottomLeft;
            bool atScreenCorner = _triggerKind == DebugTrigger.TripleTap && !_badgeShowing;
            float inX = atScreenCorner ? 0f : (atLeft ? left : right) + _triggerMargin;
            float inY = atScreenCorner ? 0f : (atTop ? top : bottom) + _triggerMargin;
            var auto = new StyleLength(StyleKeyword.Auto);
            _trigger.style.top = atTop ? new StyleLength(inY) : auto;
            _trigger.style.bottom = atTop ? auto : new StyleLength(inY);
            _trigger.style.left = atLeft ? new StyleLength(inX) : auto;
            _trigger.style.right = atLeft ? auto : new StyleLength(inX);

            _appliedSafeArea = Screen.safeArea;
        }
    }
}