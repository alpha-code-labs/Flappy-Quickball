using UnityEngine;
using Firebase;
using Firebase.Analytics;
using System.Collections.Generic;

public class FirebaseEvents : MonoBehaviour
{
    public static FirebaseEvents Instance { get; private set; }

    private bool firebaseReady = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeFirebase();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void InitializeFirebase()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task => {
            if (task.Result == DependencyStatus.Available)
            {
                firebaseReady = true;
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                Debug.Log("✅ Firebase Ready!");
            }
            else
            {
                Debug.LogError("❌ Firebase not available");
            }
        });
    }

    // ========== SIMPLE ONCLICK FUNCTIONS ==========

    [ContextMenu("Test Start Game Event")]
    public void LogStartGame()
    {
        if (!firebaseReady) return;

        var parameters = new Parameter[] {
            new Parameter("button_name", "start_game"),
            new Parameter("screen", "main_menu"),
            new Parameter("timestamp", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
        };

        FirebaseAnalytics.LogEvent("start_game_clicked", parameters);
        Debug.Log("🔥 Firebase: Start Game Event Sent!");
    }

    [ContextMenu("Test Leaderboard Event")]
    public void LogLeaderboard()
    {
        if (!firebaseReady) return;

        var parameters = new Parameter[] {
            new Parameter("button_name", "leaderboard"),
            new Parameter("screen", "main_menu"),
            new Parameter("player_score", PlayerPrefs.GetInt("HighScore", 0)),
            new Parameter("timestamp", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
        };

        FirebaseAnalytics.LogEvent("leaderboard_opened", parameters);
        Debug.Log("🔥 Firebase: Leaderboard Event Sent!");
    }


    public void LogShopEvent()
    {
        if (!firebaseReady) return;
        var parameters = new Parameter[] {
        new Parameter("button_name", "shop"),
        new Parameter("screen", "main_menu"),
        new Parameter("player_coins", CoinManager.Instance != null ? CoinManager.Instance.GetCoins() : 0),
        new Parameter("timestamp", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
    };
        FirebaseAnalytics.LogEvent("shop_opened", parameters);
        Debug.Log("🔥 Firebase: Shop Event Sent!");
    }



    public void LogPurchaseEvent()
    {
        if (!firebaseReady) return;
        FirebaseAnalytics.LogEvent("background_purchased");
        Debug.Log("🔥 Firebase: Purchase Event Sent!");
    }

    [ContextMenu("Test Share Event")]
    public void LogShare()
    {
        if (!firebaseReady) return;

        var parameters = new Parameter[] {
            new Parameter("button_name", "share"),
            new Parameter("content_type", "score"),
            new Parameter("score_shared", PlayerPrefs.GetInt("HighScore", 0)),
            new Parameter("timestamp", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
        };

        FirebaseAnalytics.LogEvent("share_clicked", parameters);
        Debug.Log("🔥 Firebase: Share Event Sent!");
    }

    [ContextMenu("Test Daily Task Event")]
    public void LogDailyTask()
    {
        if (!firebaseReady) return;

        var parameters = new Parameter[] {
            new Parameter("button_name", "daily_tasks"),
            new Parameter("screen", "main_menu"),
            new Parameter("login_date", System.DateTime.Now.ToString("yyyy-MM-dd")),
            new Parameter("timestamp", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
        };

        FirebaseAnalytics.LogEvent("daily_tasks_opened", parameters);
        Debug.Log("🔥 Firebase: Daily Task Event Sent!");
    }
}