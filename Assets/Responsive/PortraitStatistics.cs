using TMPro;
using UnityEngine;

/// <summary>Compact statistics shown above the board in portrait, where the two side panels do not fit.</summary>
public class PortraitStatistics : MonoBehaviour {
    [SerializeField] private Board board;
    [SerializeField] private TMP_Text scoreText, levelText, linesText, timeText;

    private void Update() {
        scoreText.text = board.score.ToString();
        levelText.text = board.level.ToString();
        linesText.text = board.lines.ToString();
        timeText.text = Mathf.FloorToInt(board.time).ToString();
    }
}
