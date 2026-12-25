using System;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Driver;
using UnityEngine;

/// <summary>
/// Shared leaderboard settings. The connection string is read from the
/// GEOMETRIA_MONGO_URI environment variable so credentials never live in the repo.
/// If the variable is missing, the leaderboard stays offline and the game keeps working.
/// </summary>
public static class MongoConfig {
    public const string EnvVarName = "GEOMETRIA_MONGO_URI";
    public const string DatabaseName = "GEOMETRIADELCAOS";
    public const string CollectionName = "HighScoreCollection";

    private static readonly string connectionString = Environment.GetEnvironmentVariable(EnvVarName);

    public static bool IsConfigured => !string.IsNullOrWhiteSpace(connectionString);

    public static IMongoCollection<BsonDocument> OpenCollection() {
        var settings = MongoClientSettings.FromConnectionString(connectionString);
        // Short timeouts so an offline machine fails fast instead of hanging.
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(3);
        settings.ConnectTimeout = TimeSpan.FromSeconds(3);
        return new MongoClient(settings).GetDatabase(DatabaseName).GetCollection<BsonDocument>(CollectionName);
    }
}

public class MongoConnection : MonoBehaviour {
    public static MongoConnection instance;

    //Singleton Behaviour
    private void Awake() {
        if (instance != null && instance != this) {
            Destroy(gameObject);
        } else {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }

    /// <summary>Saves the finished game's score. Skips silently if the leaderboard is offline.</summary>
    public void InitializeMongo() {
        if (!MongoConfig.IsConfigured) {
            Debug.Log("Leaderboard offline: " + MongoConfig.EnvVarName + " is not set. Score not saved.");
            return;
        }

        BsonDocument document = BuildDocument();
        if (document == null) return;

        // Run the network call off the main thread so a slow or offline server cannot freeze the game.
        Task.Run(() => {
            try {
                MongoConfig.OpenCollection().InsertOne(document);
                Debug.Log("Score saved to the leaderboard.");
            } catch (Exception e) {
                Debug.LogWarning("Leaderboard unavailable, score not saved: " + e.Message);
            }
        });
    }

    private static BsonDocument BuildDocument() {
        MenuManager menu = MenuManager.instance;
        if (menu == null) {
            Debug.LogWarning("MenuManager not found, score not saved.");
            return null;
        }

        return new BsonDocument {
            { "Name", menu.playerName },
            { "Lines_Destroyed", menu.lines_destroyed },
            { "Time", menu.current_Time },
            { "Time Played", menu.time_played },
            { "Ghost Piece", menu.ghostPiece },
            { "Score", menu.score },
            { "Level", menu.level },
            { "Total Clicks", menu.clicks }
        };
    }
}
