using UnityEngine;
using UnityEngine.UI;

/// <summary>Makes the name screen usable with a finger: bigger, and with arrows to change each letter.</summary>
[RequireComponent(typeof(CanvasScaler))]
public class NameEntryLayout : MonoBehaviour {
    [Header("Area that must fit in the screen")]
    [SerializeField] private Vector2 defaultArea = new Vector2(1920, 840);
    [SerializeField] private Vector2 touchLandscapeArea = new Vector2(760, 400);
    [SerializeField] private Vector2 touchPortraitArea = new Vector2(330, 480);

    [Header("Touch changes")]
    [SerializeField] private GameObject[] touchOnly;
    [SerializeField] private RectTransform lettersRow, doneButton;
    [SerializeField] private VerticalLayoutGroup column;
    [SerializeField] private HorizontalLayoutGroup letters;
    [SerializeField] private float touchLetterSpacing = 66f;
    [SerializeField] private float touchLettersHeight = 180f, touchDoneHeight = 60f, touchSpacing = 10f, touchColumnHeight = 356f;

    private CanvasScaler scaler;
    private ScreenShape shape;
    private bool touch;
    private RectTransform columnRect;
    private float lettersHeight, doneHeight, spacing, letterSpacing, columnHeight;

    private void Awake() {
        scaler = GetComponent<CanvasScaler>();
        lettersHeight = lettersRow.sizeDelta.y;
        doneHeight = doneButton.sizeDelta.y;
        spacing = column.spacing;
        letterSpacing = letters.spacing;
        columnRect = (RectTransform)column.transform;
        columnHeight = columnRect.sizeDelta.y;
        Apply(ScreenShape.Current, TouchMode.Active);
    }

    private void Update() {
        ScreenShape current = ScreenShape.Current;
        if (!current.Matches(shape) || TouchMode.Active != touch) {
            Apply(current, TouchMode.Active);
        }
    }

    private void Apply(ScreenShape current, bool touchActive) {
        shape = current;
        touch = touchActive;

        Vector2 touchArea = current.IsPortrait ? touchPortraitArea : touchLandscapeArea;
        ScreenShape.Fit(scaler, touch ? touchArea : defaultArea);
        lettersRow.sizeDelta = new Vector2(lettersRow.sizeDelta.x, touch ? touchLettersHeight : lettersHeight);
        doneButton.sizeDelta = new Vector2(doneButton.sizeDelta.x, touch ? touchDoneHeight : doneHeight);
        columnRect.sizeDelta = new Vector2(columnRect.sizeDelta.x, touch ? touchColumnHeight : columnHeight);
        letters.spacing = touch ? touchLetterSpacing : letterSpacing;
        column.spacing = touch ? touchSpacing : spacing;
        foreach (GameObject element in touchOnly) {
            element.SetActive(touch);
        }
    }
}
