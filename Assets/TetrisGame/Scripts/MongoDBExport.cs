using MongoDB.Bson;
using MongoDB.Driver;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

public class MongoDBExport : MonoBehaviour
{
    public static MongoDBExport instance;
    private IMongoCollection<BsonDocument> collection;
    private string playerName;
    private float time, timePlayed, score;
    private bool GhostPiece;
    private int level, lines_Destroyed;

    //list to save the info
    public List<float> scores = new List<float>();
    public List<string> playerNames = new List<string>();

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Start()
    {
        if (!MongoConfig.IsConfigured)
        {
            Debug.Log("Leaderboard offline: " + MongoConfig.EnvVarName + " is not set.");
            return;
        }
        try
        {
            collection = MongoConfig.OpenCollection();
            ExportData();

        }
        catch (System.Exception e)
        {
            Debug.LogError("MongoDB Connection Error: " + e.Message);
        }



    }

    private void ExportData()
    {
        if (collection == null) return;
        try
        {
            var allDocuments = collection.Find(new BsonDocument()).ToList();

            foreach (BsonDocument doc in allDocuments)
            {
                playerName = doc["Name"].AsString;
                time = (float)doc["Time"].ToDouble();
                timePlayed = (float)doc["Time Played"].ToDouble();
                score = (float)doc["Score"].ToDouble();
                GhostPiece = doc["Ghost Piece"].AsBoolean;
                level = doc["Level"].AsInt32;
                lines_Destroyed = doc["Lines_Destroyed"].AsInt32;
                playerNames.Add(playerName);
                scores.Add(score);
                /*
                Debug.Log($"Name: {playerName}, " +
                $"Score: {score}, " +
                $"Time: {time}, " +
                $"TimePlayed: {timePlayed}, " +
                $"GhostPiece: {GhostPiece}," +
                $" Level: {level}, " +
                $"Lines: {lines_Destroyed}");
                */
                
                for (int i = 0; i < playerNames.Count; i++)
                {
                    Debug.Log($"Player {i + 1}: {playerNames[i]}, Score: {scores[i]}");
                }
                
            }


        }
        catch (System.Exception e)
        {
            Debug.Log("Error exporting data: " + e.Message);
        }
    }
}