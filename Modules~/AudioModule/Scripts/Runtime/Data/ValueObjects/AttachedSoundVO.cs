using Modules.AudioModule.Shared;
using UnityEngine;

namespace Modules.AudioModule.Data.ValueObjects
{
    /// <summary>
    /// What IAudioService.PlayAttached asks of PlaySoundAttachedCommand and what it answers: the sound, the Transform it
    /// stays on, and the handle of the copy that started. The Service keeps one and reuses it, since the command runs while
    /// the signal is dispatched.
    /// </summary>
    internal class AttachedSoundVO
    {
        public AudioKey Key;
        public Transform Target;
        public AudioHandle Handle;
    }
}
