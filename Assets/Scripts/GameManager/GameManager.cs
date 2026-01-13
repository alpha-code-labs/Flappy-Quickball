using UnityEngine;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance { get; private set; }
    [Header("Game Objects")]
    public BallController ballController;
    public ObstacleSpawner obstacleSpawner;

    [Header("Game State")]
    public int currentScore = 0;
    public int highScore = 0;
    public bool isGameOver = false;

    private UIManager uiManager;
    private FlappyQuickballLeaderboard leaderboardManager;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }


    void Start()
    {
        // 🏀 LOAD HIGH SCORE FIRST - BEFORE ANYTHING ELSE
        LoadHighScore();

        // Get UI Manager and update display immediately
        uiManager = FindObjectOfType<UIManager>();

        // Get leaderboard manager
        leaderboardManager = FindObjectOfType<FlappyQuickballLeaderboard>();
        if (leaderboardManager == null)
        {
            Debug.LogWarning("⚠️ FlappyQuickballLeaderboard not found in scene!");
        }
        else
        {
            Debug.Log("✅ Leaderboard manager found and connected");

            // 🏀 SAVE CURRENT HIGH SCORE TO BACKEND ON START
            if (highScore > 0)
            {
                Debug.Log($"📤 Auto-saving existing high score {highScore} to backend...");
                leaderboardManager.ForceSaveCurrentHighScore();
            }
        }


        if (ballController != null && !ballController.IsBallActive())
        {
            Debug.LogWarning("⚠️ Ball was disabled at start, enabling it...");
            ballController.ForceEnable();
        }

        Debug.Log($"🎯 Game initialized - High Score: {highScore}");

        //if (DailyTaskManager.Instance != null)
        //{
        //    DailyTaskManager.Instance.OnGameStart();
        //}
    }

    // 🏀 NEW METHOD: Proper high score loading
    void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        Debug.Log($"📂 Loaded high score from PlayerPrefs: {highScore}");

        // If UI is already available, update it immediately
        if (uiManager != null)
        {
            UpdateHighScoreDisplay();
        }
    }

    // 🏀 NEW METHOD: Update high score display in UI
    void UpdateHighScoreDisplay()
    {
        if (uiManager != null)
        {
            // Force UI to refresh high score display
            uiManager.RefreshHighScoreDisplay();
        }
    }

    // In your GameManager.AddScore() method, make sure you call it like this:

    public void AddScore()
    {
        if (!isGameOver)
        {
            currentScore++;
            Debug.Log("Score: " + currentScore);

            if (currentScore > highScore)
            {
                int oldHighScore = highScore; // STORE OLD HIGH SCORE BEFORE UPDATING

                highScore = currentScore;

                // 🏀 SAVE TO PLAYERPREFS IMMEDIATELY
                PlayerPrefs.SetInt("HighScore", highScore);
                PlayerPrefs.Save();

                // 🏀 UPDATE UI IMMEDIATELY
                UpdateHighScoreDisplay();

                Debug.Log($"🎉 NEW HIGH SCORE: {highScore} (was {oldHighScore})");

                // 🏀 IMMEDIATELY UPDATE DAILY TASK WHEN HIGH SCORE IS BEATEN
                // MAKE SURE TO USE .Instance
                if (DailyTaskManager.Instance != null)
                {
                    Debug.Log($"📋 Calling OnHighScoreBeaten: {oldHighScore} -> {highScore}");
                    DailyTaskManager.Instance.OnHighScoreBeaten(currentScore, oldHighScore);
                }
                else
                {
                    Debug.LogError("❌ DailyTaskManager.Instance is null!");
                }

                // 🏀 SAVE TO BACKEND IMMEDIATELY
                if (leaderboardManager != null)
                {
                    Debug.Log("📤 Uploading new high score to backend...");
                    leaderboardManager.OnNewHighScore();
                }
                else
                {
                    Debug.LogError("❌ Leaderboard manager is null! Cannot save to backend.");
                }
            }
        }
    }
    public void GameOver()
    {
        isGameOver = true;
        obstacleSpawner.StopSpawning();

        // Stop side obstacle spawning
        SideObstacleSpawner sideSpawner = FindObjectOfType<SideObstacleSpawner>();
        if (sideSpawner != null)
        {
            sideSpawner.StopSpawning();
            Debug.Log("🛑 Side obstacle spawning stopped");
        }


        AdvancedEnemySpawner enemySpawner = FindObjectOfType<AdvancedEnemySpawner>();
        if (enemySpawner != null)
        {
            enemySpawner.StopSpawning();
            Debug.Log("🛑 Advanced enemy spawning stopped");
        }

        Debug.Log($"🎮 GAME OVER! Final Score: {currentScore}, High Score: {highScore}");

        Debug.Log($"🎮 GAME OVER! Final Score: {currentScore}, High Score: {highScore}");

        // 🏀 SAVE FINAL SCORE TO BACKEND (if it's a high score)
        if (leaderboardManager != null && currentScore >= highScore)
        {
            Debug.Log("📤 Saving final high score to backend...");
            leaderboardManager.OnGameOver(currentScore);
        }

        if (uiManager != null)
        {
            uiManager.ShowGameOver();
        }
      
        // REMOVE THIS LINE - we already handle high score in AddScore()
        // if (DailyTaskManager.Instance != null)
        // {
        //     DailyTaskManager.Instance.OnGameEnd(currentScore, oldHighScore);
        // }
    }



    // Add this method to DailyTaskManager for better high score handling:
  
    public void StartGame()
    {
        // Reset game state
        isGameOver = false;
        currentScore = 0;

        Debug.Log($"🎮 Game Started! Current High Score: {highScore}");

        // Reset achievements when starting from menu
        AchievementManager achievementManager = FindObjectOfType<AchievementManager>();
        if (achievementManager != null)
        {
            achievementManager.ResetAchievements();
        }

        // Start ball and obstacles
        ballController.Restart();
        obstacleSpawner.StartSpawning();

        // Start side obstacle spawning
        SideObstacleSpawner sideSpawner = FindObjectOfType<SideObstacleSpawner>();
        if (sideSpawner != null)
        {
            sideSpawner.StartSpawning();
            Debug.Log("🎮 GameManager: Side obstacle spawning started!");
        }
    }

    public void RestartGame()
    {
        Debug.Log("🔄 RestartGame() called");

        // Reset game state
        isGameOver = false;
        currentScore = 0;

        // Reset achievements
        AchievementManager achievementManager = FindObjectOfType<AchievementManager>();
        if (achievementManager != null)
        {
            achievementManager.ResetAchievements();
        }

        // Reset tutorial
        TutorialManager tutorialManager = FindObjectOfType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.ResetTutorial();
        }

        // CRITICAL: Don't check if ball is active, just use the stored reference
        if (ballController != null)
        {
            Debug.Log("✅ Using stored ball reference");

            // Force enable the ball first
            ballController.gameObject.SetActive(true);

            // Then restart it
            ballController.Restart();

            Debug.Log($"🏀 Ball restarted: Active = {ballController.gameObject.activeInHierarchy}");
        }
        else
        {
            Debug.LogError("❌ Ball reference is null! This should not happen.");

            // Emergency fallback: search by name
            GameObject ballObj = GameObject.Find("Ball"); // Use your actual ball name
            if (ballObj != null)
            {
                ballController = ballObj.GetComponent<BallController>();
                ballController.gameObject.SetActive(true);
                ballController.Restart();
                Debug.Log("🆘 Emergency ball recovery successful");
            }
            else
            {
                Debug.LogError("🆘 Emergency ball recovery failed!");
                return;
            }
        }

        // Rest of your restart logic...
        ObstacleSpawner spawner = FindObjectOfType<ObstacleSpawner>();
        if (spawner != null)
        {
            spawner.ResetGame();
            spawner.StartSpawning();
        }

        SideObstacleSpawner sideSpawner = FindObjectOfType<SideObstacleSpawner>();
        if (sideSpawner != null)
        {
            sideSpawner.ResetGame();
            sideSpawner.StartSpawning();
        }
        AdvancedEnemySpawner enemySpawner = FindObjectOfType<AdvancedEnemySpawner>();
        if (enemySpawner != null)
        {
            enemySpawner.ResetSpawner();
        }
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
        foreach (GameObject obstacle in obstacles)
        {
            Destroy(obstacle);
        }

        Debug.Log("✅ Game Restarted!");
    }

    public void EnableBall()
    {
        if (ballController != null)
        {
            ballController.gameObject.SetActive(true);
            ballController.Restart();
            Debug.Log("✅ Ball manually enabled and restarted");
        }
        else
        {
            Debug.LogError("❌ BallController reference is null!");
        }
    }

    public void ReturnToMenu()
    {
        // Stop everything
        isGameOver = true;
        obstacleSpawner.StopSpawning();

        // Stop side obstacle spawning
        SideObstacleSpawner sideSpawner = FindObjectOfType<SideObstacleSpawner>();
        if (sideSpawner != null)
        {
            sideSpawner.StopSpawning();
            sideSpawner.ResetGame();
            Debug.Log("🏠 Side obstacles stopped and reset");
        }

        // Clean up obstacles
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
        foreach (GameObject obstacle in obstacles)
        {
            Destroy(obstacle);
        }

        // Reset ball
        ballController.Restart();

        Debug.Log("🏠 Returned to Main Menu");
    }

    // 🏀 PUBLIC METHOD: Get current high score
    public int GetHighScore()
    {
        return PlayerPrefs.GetInt("HighScore", 0); // Default should be 0, not 50
    }

    // 🏀 PUBLIC METHOD: Force refresh high score from PlayerPrefs
    public void RefreshHighScore()
    {
        LoadHighScore();
        UpdateHighScoreDisplay();
    }

    // 🏀 PUBLIC METHOD: Force save current high score to backend
    public void ForceSaveHighScore()
    {
        if (leaderboardManager != null)
        {
            Debug.Log($"🔄 Force saving high score {highScore} to backend...");
            leaderboardManager.ForceSaveCurrentHighScore();
        }
    }

    // 🏀 DEBUG METHOD: Test high score system
    [ContextMenu("Test High Score System")]
    public void TestHighScoreSystem()
    {
        Debug.Log("🧪 Testing High Score System:");
        Debug.Log($"   Current Score: {currentScore}");
        Debug.Log($"   High Score: {highScore}");
        Debug.Log($"   PlayerPrefs High Score: {PlayerPrefs.GetInt("HighScore", -1)}");

        // Test save
        PlayerPrefs.SetInt("HighScore", 999);
        PlayerPrefs.Save();
        Debug.Log("   Set test high score to 999");

        // Test load
        RefreshHighScore();
        Debug.Log($"   After refresh: {highScore}");
    }
}