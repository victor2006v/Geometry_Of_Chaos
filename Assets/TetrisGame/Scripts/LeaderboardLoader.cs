using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>Downloads the best scores of the difficulty just played, each time the Statistics scene opens.</summary>
public class LeaderboardLoader : MonoBehaviour {
    public static LeaderboardLoader instance;

    /// <summary>True once the download has finished, whether it worked or not.</summary>
    public bool IsDone { get; private set; }

    /// <summary>Best scores, highest first. Null if the leaderboard could not be reached.</summary>
    public LeaderboardEntry[] Entries { get; private set; }

    private void Awake() {
        instance = this;
    }

    private IEnumerator Start() {
        if (LeaderboardApi.IsConfigured) {
            // Wait for the game that just ended, so the player finds it in the table.
            yield return new WaitWhile(() => ScoreUploader.instance != null && ScoreUploader.instance.IsUploading);

            using (UnityWebRequest request = LeaderboardApi.CreateGet(MenuManager.instance.difficulty)) {
                yield return request.SendWebRequest();
                Entries = ReadEntries(request);
            }
        }
        IsDone = true;
    }

    /// <summary>Scores in a finished request, highest first. Null if it failed.</summary>
    public static LeaderboardEntry[] ReadEntries(UnityWebRequest request) {
        if (request.result != UnityWebRequest.Result.Success) {
            Debug.LogWarning("Leaderboard unavailable: " + request.error);
            return null;
        }
        try {
            return JsonUtility.FromJson<LeaderboardResponse>(request.downloadHandler.text)?.scores;
        } catch (ArgumentException e) {
            Debug.LogWarning("Unexpected leaderboard response: " + e.Message);
            return null;
        }
    }
}
