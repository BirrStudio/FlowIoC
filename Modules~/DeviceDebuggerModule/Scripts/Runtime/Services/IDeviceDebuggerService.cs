using Modules.DeviceDebuggerModule.Enums;
using UnityEngine;

namespace Modules.DeviceDebuggerModule.Services
{
    /// <summary>
    /// The module's one counterpart. Injecting this interface is the sanctioned cross-module
    /// reference: a settings screen's hidden button, a cheat gesture of the game's own, anything
    /// that wants the panel open calls Show. What a game exposes on the panel is not declared
    /// here - a [DebugOption] on a signal field or a shipped step is found by the module itself.
    /// The steps a game binds instead of writing a Command sit under <see cref="Commands"/>.
    /// </summary>
    public partial interface IDeviceDebuggerService
    {
        /// <summary>False in a release build: the Root stays, the panel does not exist, every call is a no-op.</summary>
        bool IsAvailable { get; }

        bool IsOpen { get; }

        /// <summary>
        /// Whether one of the panel's text fields is being typed in. The game's input never stops
        /// for the panel, so a game that reads the keyboard leaves its keys alone meanwhile, or a
        /// WASD typed into the search walks the character. False in a release build.
        /// </summary>
        bool IsTyping { get; }

        /// <summary>
        /// Whether a point on the screen - pixels from the bottom left, the way Input System pointers
        /// and Input.mousePosition give it - is over anything of the panel: the open panel, a list
        /// one of its rows opened, the drawn trigger or the error badge. A tap on the panel reaches
        /// the game's own input too, so a game that plays on under or beside it asks this where a
        /// press begins, and leaves a press that began on the panel to the panel until its release.
        /// False in a release build.
        /// </summary>
        bool IsPointerOverPanel(Vector2 screenPosition);

        /// <summary>Opens on the tab that was open before, or the Console when an error waits unread.</summary>
        void Show();

        void Show(DebugTab tab);

        void Hide();

        void Toggle();

        /// <summary>
        /// The steps a game binds in a sequence of its own. They sit inside the interface so that
        /// the one name a game knows - the Service it injects - is also where its steps are found.
        /// Each step is a file of its own, <c>IDeviceDebuggerService.Commands.&lt;Step&gt;.cs</c>.
        /// </summary>
        public static partial class Commands
        {
        }
    }
}
