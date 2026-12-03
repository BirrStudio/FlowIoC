using System;
using UnityEngine;

namespace Modules.AdsModule.Shared.Data.ValueObjects
{
    /// <summary>
    /// The banner as the screen sees it, announced on Outgoing.BannerChanged. The rect is in
    /// screen pixels with Unity's origin at the bottom left, read from the SDK rather than
    /// assumed, and it is zero whenever the banner is not up - so a game lifts its HUD by
    /// <see cref="HeightPixels"/> or <see cref="LiftAbove"/> and never by a constant.
    /// </summary>
    public readonly struct BannerStateVO : IEquatable<BannerStateVO>
    {
        /// <summary>An ad is loaded and the banner can be shown at once.</summary>
        public readonly bool Loaded;

        /// <summary>On screen now: asked for, allowed, and loaded.</summary>
        public readonly bool Visible;

        /// <summary>Where it sits, in screen pixels from the bottom left; Rect.zero while not Visible.</summary>
        public readonly Rect ScreenRect;

        public BannerStateVO(bool loaded, bool visible, Rect screenRect)
        {
            Loaded = loaded;
            Visible = visible;
            ScreenRect = visible ? screenRect : Rect.zero;
        }

        public float HeightPixels => Visible ? ScreenRect.height : 0f;

        /// <summary>
        /// How far above the safe area's bottom edge the banner reaches - what a HUD anchored to
        /// the safe area is lifted by. Pass Screen.safeArea. A banner drawn below the safe area,
        /// as MAX does on Android, is measured from where it really ends.
        /// </summary>
        public float LiftAbove(Rect safeArea) => Visible ? Mathf.Max(0f, ScreenRect.yMax - safeArea.yMin) : 0f;

        public bool Equals(BannerStateVO other) =>
            Loaded == other.Loaded && Visible == other.Visible && ScreenRect.Equals(other.ScreenRect);

        public override bool Equals(object obj) => obj is BannerStateVO other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Loaded, Visible, ScreenRect);

        public override string ToString() =>
            Visible ? $"visible {ScreenRect.width:0}x{ScreenRect.height:0} at y {ScreenRect.y:0}" : Loaded ? "loaded, hidden" : "not loaded";
    }
}
