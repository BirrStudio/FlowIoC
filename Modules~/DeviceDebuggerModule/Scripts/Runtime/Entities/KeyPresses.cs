using UnityEngine;
#if DEVICE_DEBUGGER_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
using System;
using UnityEngine.InputSystem;
#endif

namespace Modules.DeviceDebuggerModule.Entities
{
    /// <summary>
    /// Whether a key went down this frame, read from whichever input the project has - the Input
    /// System package when it is installed and active, the old Input Manager otherwise - the way
    /// ScreenPresses reads a tap. The key is a KeyCode either way, so one config serves both, and a
    /// device without a keyboard - a phone - never answers yes.
    /// </summary>
    public class KeyPresses
    {
#if DEVICE_DEBUGGER_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
        private KeyCode _mappedCode = KeyCode.None;
        private Key _mappedKey = Key.None;
#endif

        public bool WasPressedThisFrame(KeyCode keyCode)
        {
            if (keyCode == KeyCode.None) return false;

#if DEVICE_DEBUGGER_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
            Key key = KeyOf(keyCode);
            Keyboard keyboard = Keyboard.current;

            return key != Key.None && keyboard != null && keyboard[key].wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(keyCode);
#else
            return false;
#endif
        }

        /// <summary>False for a KeyCode the project's input cannot read: a mouse or joystick button, or a key the Input System has no name for.</summary>
        public bool CanRead(KeyCode keyCode)
        {
#if DEVICE_DEBUGGER_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
            return KeyOf(keyCode) != Key.None;
#else
            return IsKey(keyCode);
#endif
        }

        /// <summary>A key of a keyboard; KeyCode numbers its buttons of mice and joysticks among its keys.</summary>
        private static bool IsKey(KeyCode keyCode)
        {
            string name = keyCode.ToString();

            return !name.StartsWith("Mouse", System.StringComparison.Ordinal) && !name.StartsWith("Joystick", System.StringComparison.Ordinal);
        }

#if DEVICE_DEBUGGER_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
        /// <summary>
        /// The Input System names most keys the way KeyCode does, case aside; the digit row, the
        /// keypad, Return, Print and the two Controls it names otherwise. Kept for the last code asked.
        /// </summary>
        private Key KeyOf(KeyCode keyCode)
        {
            if (keyCode == _mappedCode) return _mappedKey;

            string name = keyCode.ToString();

            if (name.StartsWith("Alpha", StringComparison.Ordinal)) name = "Digit" + name.Substring(5);
            else if (name.StartsWith("Keypad", StringComparison.Ordinal)) name = "Numpad" + name.Substring(6);
            else
                name = keyCode switch
                {
                    KeyCode.Return => nameof(Key.Enter),
                    KeyCode.Print => nameof(Key.PrintScreen),
                    KeyCode.LeftControl => nameof(Key.LeftCtrl),
                    KeyCode.RightControl => nameof(Key.RightCtrl),
                    KeyCode.Menu => nameof(Key.ContextMenu),
                    _ => name
                };

            _mappedCode = keyCode;
            _mappedKey = IsKey(keyCode) && Enum.TryParse(name, true, out Key key) ? key : Key.None;

            return _mappedKey;
        }
#endif
    }
}
