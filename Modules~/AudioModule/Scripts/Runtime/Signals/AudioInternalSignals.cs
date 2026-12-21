using System;
using FlowIoC.BaseModule.Signals;
using Modules.AudioModule.Data.ValueObjects;
using Modules.AudioModule.Shared;
using UnityEngine;

namespace Modules.AudioModule.Signals
{
    /// <summary>
    /// What the service says to its own commands. None of these leave the module, so they sit apart
    /// from the public holder rather than widening what the module offers.
    ///
    /// There is no Incoming and no Outgoing here. Those two halves say what a module accepts and
    /// what it announces across a boundary, and an internal signal never crosses one.
    /// </summary>
    internal class AudioInternalSignals : ISignalHolder
    {
        public Signal Initialize = new();
        // Play and PlayAt hide their runs from the Flow Console, as a tick does: a busy scene plays dozens of sounds a second,
        // and a logged run cost about 1 ms and 20 KB of garbage in the Editor, against about 3 us and 130 bytes (the
        // signal's payload) unlogged. A warning inside one still names its step.
        public Signal<AudioKey> Play = new(hideCommandLog: true);
        public Signal<AudioKey, Vector3> PlayAt = new(hideCommandLog: true);
        public Signal<AttachedSoundVO> PlayAttached = new(hideCommandLog: true);
        public Signal<AudioKey> Stop = new();
        public Signal<AudioHandle> StopCopy = new(hideCommandLog: true);
        public Signal<AudioKey> PlayMusic = new();
        public Signal StopMusic = new();
        public Signal<string, Action<bool>> LoadBank = new();
        public Signal<string> UnloadBank = new();
        public Signal<AudioSnapshot> ApplySnapshot = new();
    }
}
