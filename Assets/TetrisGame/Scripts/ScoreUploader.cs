using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>Sends finished games to the online leaderboard. Persists so an upload survives scene changes.</summary>
public class ScoreUploader : MonoBehaviour {
    public static ScoreUploader instance;

    public bool IsUploading { get; private set; }

    //Singleton Behaviour
    private void Awake() {
        if (instance != null && instance != this) {
            Destroy(gameObject);
        } else {
            instance = this;
            transform.SetParent(null); // DontDestroyOnLoad only works on root objects.
            DontDestroyOnLoad(gameObject);
        }
    }

    /// <summary>Uploads the game stored in MenuManager. Does nothing if the leaderboard is offline.</summary>
    public void UploadScore() {
        if (!LeaderboardApi.IsConfigured) {
            Debug.Log("Leaderboard offline: the API URL is not set. Score not uploaded.");
            return;
        }

        MenuManager menu = MenuManager.instance;
        StartCoroutine(Upload(new ScoreSubmission {
            name = menu.playerName,
            score = menu.score,
            lines = menu.lines_destroyed,
            level = menu.level,
            difficulty = menu.difficulty,
            clicks = menu.clicks,
            timePlayed = menu.time_played,
            ghostPiece = menu.ghostPiece
        }));
    }

    private IEnumerator Upload(ScoreSubmission submission) {
        IsUploading = true;
        using (UnityWebRequest request = LeaderboardApi.CreatePost(submission)) {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success) {
                Debug.Log("Score saved to the leaderboard.");
            } else {
                Debug.LogWarning("Score not uploaded: " + request.error);
            }
        }
        IsUploading = false;
    }
}
