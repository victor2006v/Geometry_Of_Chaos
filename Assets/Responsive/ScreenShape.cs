using UnityEngine;
using UnityEngine.UI;

/// <summary>Size, orientation and safe area of the screen. Comparing two of them tells if the layout must be redone.</summary>
public readonly struct ScreenShape {
    public readonly Vector2 Size;
    /// <summary>Part of the screen not covered by notches, rounded corners or system bars.</summary>
    public readonly Rect SafeArea;

    public bool IsPortrait => Size.y > Size.x;

    private ScreenShape(Vector2 size, Rect safeArea) {
        Size = size;
        SafeArea = safeArea;
    }

    public static ScreenShape Current => new ScreenShape(new Vector2(Screen.width, Screen.height), Screen.safeArea);

    public bool Matches(ScreenShape other) {
        return Size == other.Size && SafeArea == other.SafeArea;
    }

    /// <summary>Scales a canvas so an area of the given size always fits, whole, in the screen.</summary>
    public static void Fit(CanvasScaler scaler, Vector2 area) {
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        scaler.referenceResolution = area;
    }
}
