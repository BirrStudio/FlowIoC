using System.Collections;
using FlowIoC.BaseModule.Provider.Coroutine;
using Modules.AudioModule.Shared;
using Modules.AudioModule.Shared.Data.ValueObjects;
using Modules.AudioModule.Shared.Enums;
using UnityEngine;
using UnityEngine.Animations;

namespace Modules.AudioModule.Entities
{
    /// <summary>
    /// One AudioSource under AudioServiceRoot, reused for sound after sound. It knows which key it
    /// plays and when it started, so a full channel can take the oldest one back; the fades run
    /// on unscaled time, so a paused game still finishes a crossfade. It counts the sounds it plays
    /// (Generation), so a handle to one of them stops nothing once it plays the next, and it can
    /// stay on a Transform through a PositionConstraint of its own, made the first time it follows.
    /// </summary>
    internal class AudioVoice
    {
        private readonly ICoroutineProvider _coroutines;
        private Coroutine _fade;
        private PositionConstraint _follow;

        public AudioVoice(AudioSource source, AudioChannel channel, ICoroutineProvider coroutines)
        {
            Source = source;
            Channel = channel;
            _coroutines = coroutines;
        }

        public AudioSource Source { get; }

        public AudioChannel Channel { get; }

        /// <summary>Its number among the effect voices, which a handle names; the voice model gives it.</summary>
        public int Index { get; set; }

        /// <summary>How many sounds it has played: the one playing now is this one.</summary>
        public int Generation { get; private set; }

        public AudioKey Key { get; private set; }

        public float StartedAt { get; private set; }

        /// <summary>The level the sound plays at when no fade is running.</summary>
        public float Volume { get; private set; }

        /// <summary>The priority of the sound playing: 0 matters most, 256 least.</summary>
        public int Priority { get; private set; }

        /// <summary>Fading out on its way to stopping: still busy, no longer a copy of its sound that counts.</summary>
        public bool IsStopping { get; private set; }

        /// <summary>
        /// Playing, or fading out on its way to silence. While AudioListener.pause holds the sound
        /// a source reports that it is not playing, so a clip part-way through counts as busy too.
        /// </summary>
        public bool IsBusy =>
            _fade != null
            || (Source != null && (Source.isPlaying || (AudioListener.pause && Source.clip != null && Source.timeSamples > 0)));

        /// <summary>
        /// A source that is off plays nothing and the voice stays free. Leaving play mode disables
        /// the sources a frame before the game stops asking for sounds, and Unity would answer each
        /// ask with a warning. False when the sound did not start.
        /// </summary>
        public bool Play(AudioKey key, AudioClip clip, AudioClipCVO sound, Vector3 position, float startVolume, float pitch, float startTime = 0f)
        {
            if (Source == null || !Source.isActiveAndEnabled)
                return false;

            StopFade();
            Unfollow();

            Generation++;
            Key = key;
            Volume = sound.Volume;
            Priority = sound.Priority;
            IsStopping = false;
            StartedAt = Time.unscaledTime;

            Source.clip = clip;
            Source.loop = sound.Loop;
            Source.volume = startVolume;
            Source.pitch = pitch;
            Source.priority = sound.Priority;
            Source.rolloffMode = sound.Rolloff;
            Source.spatialBlend = sound.SpatialBlend;
            Source.minDistance = sound.MinDistance;
            Source.maxDistance = Mathf.Max(sound.MinDistance, sound.MaxDistance);
            Source.transform.position = position;
            Source.time = startTime;
            Source.Play();
            return true;
        }

        /// <summary>Moves the level to <paramref name="target"/>; stops the source at the end when asked.</summary>
        public void FadeTo(float target, float seconds, bool stopAtEnd)
        {
            StopFade();
            IsStopping = stopAtEnd;

            // A sound on its way out stays where it is: what it followed may go before its fade ends.
            if (stopAtEnd)
                Unfollow();

            if (seconds <= 0f)
            {
                Source.volume = target;

                if (stopAtEnd)
                    Stop();

                return;
            }

            _fade = _coroutines.StartCoroutine(Fade(target, seconds, stopAtEnd));
        }

        /// <summary>
        /// Keeps the voice on <paramref name="target"/> until its sound ends, it is stopped, or it
        /// plays another sound.
        /// </summary>
        public void Follow(Transform target)
        {
            if (Source == null || target == null)
                return;

            if (_follow == null)
            {
                _follow = Source.gameObject.AddComponent<PositionConstraint>();
                _follow.weight = 1f;
                _follow.translationAtRest = Vector3.zero;
                _follow.translationOffset = Vector3.zero;
                _follow.locked = true;
            }

            var source = new ConstraintSource { sourceTransform = target, weight = 1f };
            if (_follow.sourceCount == 0)
                _follow.AddSource(source);
            else
                _follow.SetSource(0, source);

            _follow.constraintActive = true;

            // A loop lets go when it is stopped. A one-shot that ends on its own lets go as it ends, or
            // the idle voice would go on following a Transform that may be destroyed by then.
            if (!Source.loop)
                _coroutines.StartCoroutine(UnfollowWhenDone(Generation));
        }

        public void Stop()
        {
            StopFade();
            Unfollow();
            IsStopping = false;

            if (Source == null)
                return;

            Source.Stop();
            Source.clip = null;
            Key = default;
        }

        private IEnumerator Fade(float target, float seconds, bool stopAtEnd)
        {
            float from = Source.volume;
            float elapsed = 0f;

            while (elapsed < seconds && Source != null)
            {
                elapsed += Time.unscaledDeltaTime;
                Source.volume = Mathf.Lerp(from, target, elapsed / seconds);
                yield return null;
            }

            _fade = null;

            if (Source == null)
                yield break;

            Source.volume = target;

            if (stopAtEnd)
                Stop();
        }

        private IEnumerator UnfollowWhenDone(int generation)
        {
            while (Generation == generation && IsBusy)
                yield return null;

            // A voice that went on to another sound keeps what that sound follows.
            if (Generation == generation)
                Unfollow();
        }

        private void Unfollow()
        {
            if (_follow != null && _follow.constraintActive)
                _follow.constraintActive = false;
        }

        private void StopFade()
        {
            if (_fade == null)
                return;

            _coroutines.StopCoroutine(_fade);
            _fade = null;
        }
    }
}
