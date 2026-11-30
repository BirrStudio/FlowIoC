using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.DeviceDebuggerModule.Constants;
using Modules.DeviceDebuggerModule.Enums;
using Modules.DeviceDebuggerModule.Models;

namespace Modules.DeviceDebuggerModule.Controllers
{
    /// <summary>
    /// Which tab opens: the one asked for; for Last, the Console when an error waits unread, else
    /// the config's OpenTab, or whichever was open when it says Last. A tab the config does not show is never opened - the first shown one
    /// is, in the bar's order. Then the panel is open and the mediator is told.
    /// </summary>
    internal class ShowPanelCommand : Command
    {
        [Inject] private IDeviceDebuggerModel _model { get; set; }
        [SignalParam] private DebugTab _tab { get; set; }

        public override void Execute()
        {
            if (!DeviceDebuggerConstants.IsAvailable) return;

            DebugTab tab = _tab;

            DebugTabs shown = _model.Config.Tabs;

            if (tab == DebugTab.Last)
            {
                if (_model.Logs.UnreadErrors > 0 && IsShown(DebugTab.Console, shown))
                    tab = DebugTab.Console;
                else
                    tab = _model.Config.OpenTab != DebugTab.Last ? _model.Config.OpenTab : _model.ActiveTab;
            }

            if (!IsShown(tab, shown)) tab = FirstShown(shown);

            _model.SetActiveTab(tab);
            _model.SetOpen(true);

            // The badge counts what has not been looked at; the Console on screen is looking.
            if (tab == DebugTab.Console) _model.Logs.MarkErrorsRead();
        }

        private static bool IsShown(DebugTab tab, DebugTabs shown) =>
            tab != DebugTab.Last && (shown & (DebugTabs) (1 << ((int) tab - 1))) != 0;

        private static DebugTab FirstShown(DebugTabs shown)
        {
            foreach (DebugTab tab in new[] {DebugTab.Console, DebugTab.Options, DebugTab.Signals, DebugTab.Stats, DebugTab.Info})
            {
                if (IsShown(tab, shown)) return tab;
            }

            return DebugTab.Console;
        }
    }
}
