using Firebase;
using Firebase.Analytics;
using System;
using UnityEngine;

public class FirebaseManager : MonoBehaviour
{
    public static FirebaseManager Instance;
    Firebase.DependencyStatus dependencyStatus = Firebase.DependencyStatus.UnavailableOther;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
    }

    void Start()
    { 
        InitializeFirebase();
    }

    void InitializeFirebase()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            dependencyStatus = task.Result;
            if (dependencyStatus == Firebase.DependencyStatus.Available)
            {
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                Debug.Log("Firebase initialized successfully!");
                LogGameStarted();
            }
            else
            {
                Debug.LogError($"Failed to initialize Firebase: {dependencyStatus}");
            }
        });
    }
    //firebase events doesnot work like this
    public void LogGameStarted()
    {
        if (dependencyStatus == Firebase.DependencyStatus.Available)
        {
            FirebaseAnalytics.LogEvent("Game_Started");
            Debug.Log("GameStarted");
        }
        else
        {
            Debug.LogError("Firebase not initialized! Cannot Start Game");
        }
    }
    public void LogLevelStartedEvent(string level)
    {
        if (dependencyStatus == Firebase.DependencyStatus.Available)
        {
            FirebaseAnalytics.LogEvent("level_started",
                new Parameter("level", level));
            Debug.Log("Logged level started event: " + level);
        }
        else
        {
            Debug.LogError("Firebase not initialized! Cannot log level started event.");
        }
    }

    public void LogLevelEndEvent(string level, int scoreGroup)
    {
        if (dependencyStatus == Firebase.DependencyStatus.Available)
        {
            FirebaseAnalytics.LogEvent("level_end",
                new Parameter("level", level),
                new Parameter("scoregroup", GetScoreGroup(scoreGroup)));
            Debug.Log("Logged level end event: " + level + " Score of this level :" + GetScoreGroup(scoreGroup));
        }
        else
        {
            Debug.LogError("Firebase not initialized! Cannot log level completed event.");
        }
    }
    string GetScoreGroup(int score)
    {
        if (score < 0)
        {
            return "Unknown"; // Handle negative scores as needed
        }

        int roundedScore = ((score + 9) / 10) * 10; // Round the score to the nearest 10
        int lowerBound = Math.Max(0, roundedScore - 10); // Calculate the lower bound of the group

        return $"{lowerBound + 1}-{roundedScore}"; // Generate the scoregroup string
    }

}

