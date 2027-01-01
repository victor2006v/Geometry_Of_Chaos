using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Adapts a menu to any screen. The scene is designed in landscape; on a taller than wide screen,
/// the elements in the list move to their portrait position.
/// </summary>
[RequireComponent(typeof(CanvasScaler))]
public class ResponsiveMenu : MonoBehaviour {
    /// <summary>Where an element goes in portrait. Do not add elements moved by an Animator: it would overwrite them.</summary>
    [Serializable]
    private class PortraitRect {
        public RectTransform target;
        public Vector2 position;
        public Vector2 size;

        [NonSerialized] public Vector2 landscapePosition, landscapeSize;
    }

    [Header("Area that must fit in the screen")]
    [SerializeField] private Vector2 landscapeArea = new Vector2(1920, 840);
    [SerializeField] private Vector2 portraitArea = new Vector2(1080, 1080);

    [Header("Portrait changes")]
    [SerializeField] private PortraitRect[] portraitRects;
    [Tooltip("Hides the submenus that wait outside the panel. A portrait screen is tall enough to show them.")]
    [SerializeField] private RectMask2D portraitMask;

    private CanvasScaler scaler;
    private ScreenShape shape;

    private void Awake() {
        scaler = GetComponent<CanvasScaler>();
        foreach (PortraitRect rect in portraitRects) {
            rect.landscapePosition = rect.target.anchoredPosition;
            rect.landscapeSize = rect.target.sizeDelta;
        }
        Apply(ScreenShape.Current);
    }

    private void Update() {
        ScreenShape current = ScreenShape.Current;
        if (!current.Matches(shape)) {
            Apply(current);
        }
    }

    private void Apply(ScreenShape current) {
        shape = current;
        ScreenShape.Fit(scaler, current.IsPortrait ? portraitArea : landscapeArea);
        foreach (PortraitRect rect in portraitRects) {
            rect.target.anchoredPosition = current.IsPortrait ? rect.position : rect.landscapePosition;
            rect.target.sizeDelta = current.IsPortrait ? rect.size : rect.landscapeSize;
        }
        if (portraitMask != null) {
            portraitMask.enabled = current.IsPortrait;
        }
    }
}
