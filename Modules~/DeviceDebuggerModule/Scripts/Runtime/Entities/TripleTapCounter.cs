using UnityEngine;

namespace Modules.DeviceDebuggerModule.Entities
{
    /// <summary>
    /// Counts the presses that land in the TripleTap zone. The zone catches nothing - a button of
    /// the game's under it still takes the press - so the presses are read from the input itself
    /// and handed in here, in panel coordinates. Three inside the zone within the window complete
    /// the count; a press elsewhere, or one after the window ran out, starts it again.
    /// </summary>
    public class TripleTapCounter
    {
        private int _taps;
        private float _firstTapAt;

        /// <summary>True on the press that completes three.</summary>
        public bool Press(Vector2 position, Rect zone, float now, float windowSeconds)
        {
            if (!zone.Contains(position))
            {
                _taps = 0;
                return false;
            }

            if (_taps == 0 || now - _firstTapAt > windowSeconds)
            {
                _taps = 0;
                _firstTapAt = now;
            }

            _taps++;

            if (_taps < 3) return false;

            _taps = 0;
            return true;
        }
    }
}
