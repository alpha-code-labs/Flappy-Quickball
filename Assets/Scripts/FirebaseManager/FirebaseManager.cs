using UnityEngine;
using Firebase;
using Firebase.Analytics;
using Firebase.Messaging;
using Firebase.Extensions;

public class FirebaseManager : MonoBehaviour
{
    FirebaseApp app;

    void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                app = FirebaseApp.DefaultInstance;
                Debug.Log("Firebase is ready!");

                // NOW initialize the actual services you want to use
                InitializeAnalytics();
                InitializeMessaging();
            }
            else
            {
                Debug.LogError($"Could not resolve all Firebase dependencies: {dependencyStatus}");
            }
        });
    }

    void InitializeAnalytics()
    {
        FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
        FirebaseAnalytics.LogEvent("app_started");
        Debug.Log("Firebase Analytics initialized!");
    }

    void InitializeMessaging()
    {
        FirebaseMessaging.MessageReceived += OnMessageReceived;
        FirebaseMessaging.TokenReceived += OnTokenReceived;
        Debug.Log("Firebase Messaging initialized!");
    }

    void OnTokenReceived(object sender, TokenReceivedEventArgs token)
    {
        Debug.Log($"FCM Token: {token.Token}");
    }

    void OnMessageReceived(object sender, MessageReceivedEventArgs e)
    {
        Debug.Log($"Notification received: {e.Message.Notification?.Title}");
    }
}