using System.Collections;
using TMPro;
using UnityEngine;

public class HighScore_Table : MonoBehaviour
{
    private const float RowHeight = 20f;

    [SerializeField] private Transform entryContainer;
    [SerializeField] private Transform entryTemplate;

    // Texts inside entryTemplate: fill them in, then clone the template to add a row.
    [SerializeField] private TextMeshPro postText;
    [SerializeField] private TextMeshPro scoreText;
    [SerializeField] private TextMeshPro nameText;

    private int rowCount;

    private void Awake() {
        entryTemplate.gameObject.SetActive(false);

        TMP_Text title = transform.Find("HighScore Title").GetComponent<TMP_Text>();
        title.enableWordWrapping = false;
        title.text = "TOP " + DifficultyName(MenuManager.instance.difficulty);
    }

    private IEnumerator Start() {
        yield return new WaitUntil(() => LeaderboardLoader.instance != null && LeaderboardLoader.instance.IsDone);

        LeaderboardEntry[] entries = LeaderboardLoader.instance.Entries;
        if (entries == null) {
            scoreText.enableWordWrapping = false;
            AddRow("", "OFFLINE", "");
            yield break;
        }

        AddRow("POS", "SCORE", "NAME");
        for (int i = 0; i < entries.Length; i++) {
            AddRow(FormatRank(i + 1), entries[i].score.ToString(), entries[i].name);
        }
    }

    private void AddRow(string position, string score, string playerName) {
        postText.text = position;
        scoreText.text = score;
        nameText.text = playerName;

        GameObject row = Instantiate(entryTemplate.gameObject, entryContainer);
        row.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -RowHeight * rowCount);
        row.SetActive(true);
        rowCount++;
    }

    private static string DifficultyName(int difficulty) {
        switch (difficulty) {
            case 1: return "CLASSIC";
            case 2: return "HARD";
            default: return "EXTREME";
        }
    }

    // The table shows ten rows at most, so 11TH-13TH and 21ST need no special case.
    private static string FormatRank(int rank) {
        switch (rank) {
            case 1: return "1ST";
            case 2: return "2ND";
            case 3: return "3RD";
            default: return rank + "TH";
        }
    }
}
