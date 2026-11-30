using System.Collections.Generic;
using UnityEngine;
#if DEVICE_DEBUGGER_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

namespace Modules.DeviceDebuggerModule.Entities
{
    /// <summary>
    /// The presses that began this frame, in screen pixels with the origin at the bottom left:
    /// each finger that touched down, and the mouse's left button in the Editor. Read from
    /// whichever input the project has - the Input System package when it is installed and active,
    /// the old Input Manager otherwise - so the TripleTap zone can count presses without catching
    /// them.
    /// </summary>
    public class ScreenPresses
    {
        private readonly List<Vector2> _presses = new();
#if DEVICE_DEBUGGER_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
        private HashSet<int> _seenBefore = new();
        private HashSet<int> _seenNow = new();
#endif

        public IReadOnlyList<Vector2> ThisFrame()
        {
            _presses.Clear();

#if DEVICE_DEBUGGER_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
            Touchscreen touchscreen = Touchscreen.current;

            _seenNow.Clear();

            if (touchscreen != null)
            {
                // A touch is new when its id was not there last frame. wasPressedThisFrame missed the
                // first touch of a session on Android - the device arrives with that touch, so there
                // is no frame before it to compare against - and the first of three taps was lost.
                foreach (TouchControl touch in touchscreen.touches)
                {
                    int id = touch.touchId.ReadValue();

                    if (id == 0 || touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.None) continue;

                    _seenNow.Add(id);

                    if (!_seenBefore.Contains(id)) _presses.Add(touch.position.ReadValue());
                }
            }

            (_seenBefore, _seenNow) = (_seenNow, _seenBefore);

            // A device may report a touch as the mouse too; the touches are the presses there.
            Mouse mouse = Mouse.current;

            if (_presses.Count == 0 && mouse != null && mouse.leftButton.wasPressedThisFrame)
                _presses.Add(mouse.position.ReadValue());
#elif ENABLE_LEGACY_INPUT_MANAGER
            for (int index = 0; index < Input.touchCount; index++)
            {
                Touch touch = Input.GetTouch(index);

                if (touch.phase == TouchPhase.Began) _presses.Add(touch.position);
            }

            // A touch is also reported as the mouse unless the project turned that off; on a
            // device the touches above are the presses, so the mouse is read only without them.
            if (Input.touchCount == 0 && Input.GetMouseButtonDown(0)) _presses.Add(Input.mousePosition);
#endif

            return _presses;
        }
    }
}
