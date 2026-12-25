using System;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Requests to the online leaderboard. The game only knows the public URL of the API
/// (see the leaderboard-api folder); the database credentials stay on the server.
/// </summary>
public static class LeaderboardApi {
    // Public URL of the deployed API.
    // If it is empty the leaderboard stays offline and the game keeps working.
    private const string Url = "https://geometryofchaos.vercel.app/api/scores";
    private const int TimeoutSeconds = 10;

    public static bool IsConfigured => !string.IsNullOrEmpty(Url);

    public static UnityWebRequest CreateGet(int difficulty) {
        UnityWebRequest request = UnityWebRequest.Get(Url + "?difficulty=" + difficulty);
        request.timeout = TimeoutSeconds;
        return request;
    }

    public static UnityWebRequest CreatePost(ScoreSubmission submission) {
        UnityWebRequest request = UnityWebRequest.Post(Url, JsonUtility.ToJson(submission), "application/json");
        request.timeout = TimeoutSeconds;
        return request;
    }
}

/// <summary>A finished game, as the API expects it.</summary>
[Serializable]
public class ScoreSubmission {
    public string name;
    public int score, lines, level, difficulty, clicks;
    public float timePlayed;
    public bool ghostPiece;
}

[Serializable]
public class LeaderboardEntry {
    public string name;
    public int score;
}

[Serializable]
public class LeaderboardResponse {
    public LeaderboardEntry[] scores;
}
