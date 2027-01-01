using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Adapts the game to any screen: next to the board there are the statistics in landscape;
/// in portrait, hold, statistics and next go above it and the on-screen buttons below.
/// </summary>
public class GameLayout : MonoBehaviour {
    // Canvas units of a board cell. The camera is adjusted so a cell is always one world unit,
    // because the items fall and stop at world positions.
    private const float CellSize = 45f;

    [SerializeField] private Camera gameCamera;
    [SerializeField] private CanvasScaler gameScaler, touchScaler;
    [Tooltip("Parent of the board and everything around it.")]
    [SerializeField] private RectTransform gamePanel;
    [Tooltip("Parent of the on-screen buttons. It is kept away from notches.")]
    [SerializeField] private RectTransform touchArea;
    [SerializeField] private GameObject[] landscapeOnly, portraitOnly;

    [Header("Area that must fit in the screen")]
    [SerializeField] private Vector2 landscapeArea = new Vector2(1920, 1080);
    [SerializeField] private Vector2 portraitArea = new Vector2(620, 1410);

    [Header("Portrait changes")]
    [Tooltip("Distance from the center of the screen to the center of the board.")]
    [SerializeField] private Vector2 portraitBoardOffset = new Vector2(0, 60);
    [SerializeField] private Transform[] holdPieces, nextPieces;
    [Tooltip("From the center of the board. The next piece goes on the opposite side.")]
    [SerializeField] private Vector2 portraitHoldPosition = new Vector2(-230, 543);
    [SerializeField] private float portraitPieceScale = 0.75f;

    private Pose2D[] holdPoses, nextPoses;
    private ScreenShape shape;

    private struct Pose2D {
        public Vector3 position, scale;
    }

    private void Awake() {
        holdPoses = SavePoses(holdPieces);
        nextPoses = SavePoses(nextPieces);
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
        bool portrait = current.IsPortrait;

        // The area has to fit inside the safe area, not just inside the screen.
        Vector2 area = portrait ? portraitArea : landscapeArea;
        float pixelsPerUnit = Mathf.Min(current.SafeArea.width / area.x, current.SafeArea.height / area.y);
        ScreenShape.Fit(gameScaler, current.Size / pixelsPerUnit);
        ScreenShape.Fit(touchScaler, current.Size / pixelsPerUnit);
        touchArea.anchorMin = current.SafeArea.min / current.Size;
        touchArea.anchorMax = current.SafeArea.max / current.Size;

        // Moving the camera the opposite way keeps the board at the world origin.
        Vector2 boardOffset = (current.SafeArea.center - current.Size / 2f) / pixelsPerUnit;
        if (portrait) {
            boardOffset += portraitBoardOffset;
        }
        gamePanel.anchoredPosition = boardOffset;
        gameCamera.orthographicSize = current.Size.y / pixelsPerUnit / 2f / CellSize;
        gameCamera.transform.position = new Vector3(
            -boardOffset.x / CellSize, -boardOffset.y / CellSize, gameCamera.transform.position.z);

        PlacePieces(holdPieces, holdPoses, portrait, portraitHoldPosition);
        PlacePieces(nextPieces, nextPoses, portrait, new Vector2(-portraitHoldPosition.x, portraitHoldPosition.y));

        foreach (GameObject element in landscapeOnly) {
            element.SetActive(!portrait);
        }
        foreach (GameObject element in portraitOnly) {
            element.SetActive(portrait);
        }
    }

    private static Pose2D[] SavePoses(Transform[] elements) {
        Pose2D[] poses = new Pose2D[elements.Length];
        for (int i = 0; i < elements.Length; i++) {
            poses[i] = new Pose2D { position = elements[i].localPosition, scale = elements[i].localScale };
        }
        return poses;
    }

    private void PlacePieces(Transform[] elements, Pose2D[] landscape, bool portrait, Vector2 portraitPosition) {
        for (int i = 0; i < elements.Length; i++) {
            Vector3 position = landscape[i].position;
            elements[i].localPosition = portrait
                ? new Vector3(portraitPosition.x, portraitPosition.y, position.z)
                : position;
            elements[i].localScale = landscape[i].scale * (portrait ? portraitPieceScale : 1f);
        }
    }
}
