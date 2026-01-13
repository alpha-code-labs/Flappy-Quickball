using UnityEngine;
using TMPro;
using DG.Tweening;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("UI Panels")]
    public GameObject mainMenuUI;
    public GameObject gameplayUI;
    public GameObject gameOverUI;
    public GameObject profileBox;
    public GameObject leaderboardPanel;

    [Header("Gameplay UI")]
    public TextMeshProUGUI scoreText;

    [Header("Main Menu UI")]
    public TextMeshProUGUI highScoreText;

    [Header("Game Over UI")]
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI bestScoreText;

    [Header("Animated Buttons")]
    public Button playButton;
    public Button profileButton;
    public Button leaderboardButton;
    public Button playAgainButton;
    public Button mainMenuButton;
    public Button pauseButton;
    public Button dailyTaskButton;

    [Header("Pause Button Sprites")]
    public Image pauseButtonImage; // The Image component of the pause button
    public Sprite pauseSprite; // Pause icon (||)
    public Sprite resumeSprite; // Play/Resume icon (▶)

    [Header("Animation Settings")]
    public float buttonScaleAmount = 1.1f;
    public float buttonAnimationDuration = 0.1f;
    public float panelFadeInDuration = 0.3f;
    public float scoreCountDuration = 0.5f;

    private GameManager gameManager;
    private FlappyQuickballLeaderboard leaderboardManager;

    [Header("Coin Display")]
    public TextMeshProUGUI mainMenuCoinText;

    public bool isPaused = false;
    public DailyTaskUI dailyTaskUI;

    public Button quitButton;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            SetupButtonAnimations();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        leaderboardManager = FindObjectOfType<FlappyQuickballLeaderboard>();

        // Initialize pause button sprite
        UpdatePauseButtonSprite();

        ShowMainMenu();
    }

    void SetupButtonAnimations()
    {
        // Setup all button animations with debugging
        SetupButtonAnimation(playButton, "Play Button");
        SetupButtonAnimation(profileButton, "Profile Button");
        SetupButtonAnimation(leaderboardButton, "Leaderboard Button");
        SetupButtonAnimation(playAgainButton, "Play Again Button");
        SetupButtonAnimation(mainMenuButton, "Main Menu Button");
        SetupButtonAnimation(pauseButton, "Pause Button");
        SetupButtonAnimation(dailyTaskButton, "Daily Task Button");
        SetupButtonAnimation(quitButton, "Quit Button");
    }

    void SetupButtonAnimation(Button button, string buttonName = "Unknown Button")
    {
        if (button == null)
        {
            Debug.LogWarning($"❌ {buttonName} is not assigned in UIManager!");
            return;
        }

        // Check if ButtonAnimationEvents already exists
        ButtonAnimationEvents existingEvents = button.GetComponent<ButtonAnimationEvents>();
        if (existingEvents != null)
        {
            DestroyImmediate(existingEvents);
        }

        // Store original scale
        Vector3 originalScale = button.transform.localScale;

        // Ensure we start at original scale
        button.transform.localScale = originalScale;

        // Add animation events component
        var buttonEvents = button.gameObject.AddComponent<ButtonAnimationEvents>();

        // On pointer down - scale down slightly
        buttonEvents.onPointerDown = () => {
            button.transform.DOKill();
            button.transform.DOScale(originalScale * 0.95f, buttonAnimationDuration)
                .SetEase(Ease.OutQuart);
            Debug.Log($"🔽 {buttonName} pressed down");
        };

        // On pointer up - scale to target then back to normal
        buttonEvents.onPointerUp = () => {
            button.transform.DOKill();
            button.transform.DOScale(originalScale * buttonScaleAmount, buttonAnimationDuration)
                .SetEase(Ease.OutQuart)
                .OnComplete(() => {
                    button.transform.DOScale(originalScale, buttonAnimationDuration)
                        .SetEase(Ease.OutQuart);
                });
            Debug.Log($"🔼 {buttonName} released");
        };

        // On pointer exit - return to normal scale
        buttonEvents.onPointerExit = () => {
            button.transform.DOKill();
            button.transform.DOScale(originalScale, buttonAnimationDuration)
                .SetEase(Ease.OutQuart);
            Debug.Log($"↗️ {buttonName} pointer exit");
        };

        Debug.Log($"✅ {buttonName} animation setup complete!");
    }

    void Update()
    {
        // Update score during gameplay with animation
        if (gameplayUI.activeInHierarchy && gameManager != null)
        {
            AnimateScoreText(gameManager.currentScore);
        }
    }

    void AnimateScoreText(int newScore)
    {
        if (scoreText != null)
        {
            // Only animate if score actually changed
            if (scoreText.text != newScore.ToString())
            {
                scoreText.text = newScore.ToString();

                // Pulse animation for score change
                scoreText.transform.DOKill();
                scoreText.transform.DOScale(1.2f, 0.1f)
                    .SetEase(Ease.OutQuart)
                    .OnComplete(() => {
                        scoreText.transform.DOScale(1f, 0.1f)
                            .SetEase(Ease.OutQuart);
                    });
            }
        }
    }

    public void ShowMainMenu()
    {
        // Fade out current panel first
        FadeOutAllPanels(() => {
            mainMenuUI.SetActive(true);
            gameplayUI.SetActive(false);
            gameOverUI.SetActive(false);
            profileBox.SetActive(false);
            leaderboardPanel.SetActive(false);

            // Animate main menu entrance
            AnimatePanelEntrance(mainMenuUI);
        });

        // Refresh high score and coins
        if (gameManager != null)
        {
            gameManager.RefreshHighScore();
            if (highScoreText != null)
            {
                AnimateNumberText(highScoreText, gameManager.GetHighScore());
            }
        }

        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.RefreshCoinDisplay();
        }

        Debug.Log("Main Menu Shown");
    }

    public void ShowGameplay()
    {
        FadeOutAllPanels(() => {
            mainMenuUI.SetActive(false);
            gameplayUI.SetActive(true);
            gameOverUI.SetActive(false);
            profileBox.SetActive(false);
            leaderboardPanel.SetActive(false);

            // Animate gameplay UI entrance
            AnimatePanelEntrance(gameplayUI);
        });

        // Reset pause state
        isPaused = false;
        Time.timeScale = 1f;
        UpdatePauseButtonSprite(); // Ensure pause button shows correct sprite

        // Show tutorial
        TutorialManager tutorialManager = FindObjectOfType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.ShowTutorial();
        }

        Debug.Log("Gameplay UI Shown");
    }

    public void ShowGameOver()
    {
        FadeOutAllPanels(() => {
            mainMenuUI.SetActive(false);
            gameplayUI.SetActive(false);
            gameOverUI.SetActive(true);
            profileBox.SetActive(false);
            leaderboardPanel.SetActive(false);

            // Animate game over entrance
            AnimatePanelEntrance(gameOverUI);
            AnimateGameOverScores();
        });

        Debug.Log("Game Over UI Shown");
    }

    void AnimateGameOverScores()
    {
        if (gameManager != null)
        {
            int currentScore = gameManager.currentScore;
            int highScore = gameManager.GetHighScore();

            // Animate final score counting up
            if (finalScoreText != null)
            {
                AnimateNumberCountUp(finalScoreText, 0, currentScore, scoreCountDuration);
            }

            // Animate high score
            if (bestScoreText != null)
            {
                // Delay high score animation slightly
                DOVirtual.DelayedCall(scoreCountDuration * 0.5f, () => {
                    AnimateNumberText(bestScoreText, highScore);

                    // Check for new record
                    if (currentScore >= highScore)
                    {
                        bestScoreText.DOColor(Color.yellow, 0.3f);
                        // Add celebration effect
                        bestScoreText.transform.DOShakeScale(0.5f, 0.3f, 10, 90, false);
                    }
                    else
                    {
                        bestScoreText.DOColor(Color.white, 0.3f);
                    }
                });
            }
        }
    }

    void AnimateNumberCountUp(TextMeshProUGUI textComponent, int startValue, int endValue, float duration)
    {
        if (textComponent == null) return;

        DOTween.To(() => startValue, x => {
            textComponent.text = x.ToString();
        }, endValue, duration)
        .SetEase(Ease.OutQuart);
    }

    void AnimateNumberText(TextMeshProUGUI textComponent, int value)
    {
        if (textComponent == null) return;

        textComponent.text = value.ToString();
        textComponent.transform.DOKill();
        textComponent.transform.DOScale(1.1f, 0.2f)
            .SetEase(Ease.OutQuart)
            .OnComplete(() => {
                textComponent.transform.DOScale(1f, 0.2f)
                    .SetEase(Ease.OutQuart);
            });
    }

    void AnimatePanelEntrance(GameObject panel)
    {
        if (panel == null) return;

        // Set initial state
        CanvasGroup canvasGroup = panel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = panel.AddComponent<CanvasGroup>();
        }

        canvasGroup.alpha = 0f;
        panel.transform.localScale = Vector3.one * 0.8f;

        // Animate entrance
        canvasGroup.DOFade(1f, panelFadeInDuration).SetEase(Ease.OutQuart);
        panel.transform.DOScale(Vector3.one, panelFadeInDuration).SetEase(Ease.OutBack);
    }

    void FadeOutAllPanels(System.Action onComplete)
    {
        // Find all active panels and fade them out
        GameObject[] panels = { mainMenuUI, gameplayUI, gameOverUI, profileBox, leaderboardPanel };
        int panelsToFade = 0;
        int panelsFaded = 0;

        foreach (GameObject panel in panels)
        {
            if (panel != null && panel.activeInHierarchy)
            {
                panelsToFade++;
                CanvasGroup canvasGroup = panel.GetComponent<CanvasGroup>();
                if (canvasGroup == null)
                {
                    canvasGroup = panel.AddComponent<CanvasGroup>();
                }

                canvasGroup.DOFade(0f, panelFadeInDuration * 0.5f)
                    .SetEase(Ease.InQuart)
                    .OnComplete(() => {
                        panelsFaded++;
                        if (panelsFaded >= panelsToFade)
                        {
                            onComplete?.Invoke();
                        }
                    });
            }
        }

        // If no panels to fade, call onComplete immediately
        if (panelsToFade == 0)
        {
            onComplete?.Invoke();
        }
    }

    public void ShowProfile()
    {
        FadeOutAllPanels(() => {
            mainMenuUI.SetActive(false);
            gameplayUI.SetActive(false);
            gameOverUI.SetActive(false);
            profileBox.SetActive(true);
            leaderboardPanel.SetActive(false);

            AnimatePanelEntrance(profileBox);
        });

        Debug.Log("Profile Box Shown");
    }

    public void CloseProfile()
    {
        ShowMainMenu();
        Debug.Log("Profile Box Closed");
    }

    public void ShowLeaderboard()
    {
        FadeOutAllPanels(() => {
            mainMenuUI.SetActive(false);
            gameplayUI.SetActive(false);
            gameOverUI.SetActive(false);
            profileBox.SetActive(false);
            leaderboardPanel.SetActive(true);

            AnimatePanelEntrance(leaderboardPanel);

            if (leaderboardManager != null)
            {
                leaderboardManager.LoadLeaderboard();
            }
        });

        Debug.Log("Leaderboard Shown");
    }

    public void CloseLeaderboard()
    {
        ShowMainMenu();
        Debug.Log("Leaderboard Closed");
    }

    public void UpdateCoinDisplay(int coinAmount)
    {
        if (mainMenuCoinText != null)
        {
            AnimateNumberText(mainMenuCoinText, coinAmount);
            Debug.Log($"💰 Main menu coin display updated: {coinAmount}");
        }
    }

    public void OnDailyTaskButtonClick()
    {
        Debug.Log("Daily Task Button Clicked");
        if (dailyTaskUI != null)
        {
            dailyTaskUI.ShowDailyTaskPanel();
        }
    }

    // Button Click Handlers with animations
    public void OnPlayButtonClick()
    {
        Debug.Log("Play Button Clicked");
        ShowGameplay();

        TutorialManager tutorialManager = FindObjectOfType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.ShowTutorial();
        }

        if (gameManager != null)
        {
            gameManager.StartGame();
        }
    }

    public void OnPlayAgainButtonClick()
    {
        Debug.Log("🔄 Play Again Button Clicked");

        // STEP 1: Force enable and restart ball FIRST
        EnableBallForRestart();

        // STEP 2: Show gameplay UI
        ShowGameplay();

        // STEP 3: Setup tutorial
        TutorialManager tutorialManager = FindObjectOfType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.ShowTutorial();
        }

        // STEP 4: Restart game (this will also call ball.Restart() again for safety)
        if (gameManager != null)
        {
            gameManager.RestartGame();
        }

        Debug.Log("✅ Play Again completed");
    }


    private void EnableBallForRestart()
    {
        Debug.Log("🏀 EnableBallForRestart() called");

        BallController ball = null;

        // Method 1: Try FindObjectOfType with includeInactive = true
        ball = FindObjectOfType<BallController>(true); // This should find inactive objects too

        if (ball == null)
        {
            Debug.Log("🔍 Method 1 failed, trying Method 2...");
            // Method 2: Try finding by tag "Ball" 
            GameObject ballObj = GameObject.FindGameObjectWithTag("Ball");
            if (ballObj != null)
            {
                ball = ballObj.GetComponent<BallController>();
                Debug.Log("🔍 Found ball using tag 'Ball'");
            }
        }

        if (ball == null)
        {
            Debug.Log("🔍 Method 2 failed, trying Method 3...");
            // Method 3: Try finding by GameObject name
            GameObject ballObj = GameObject.Find("Ball"); // Replace "Ball" with actual name
            if (ballObj != null)
            {
                ball = ballObj.GetComponent<BallController>();
                Debug.Log("🔍 Found ball using GameObject name");
            }
        }

        if (ball == null)
        {
            Debug.Log("🔍 Method 3 failed, trying Method 4...");
            // Method 4: Try finding all GameObjects with Ball tag (even inactive)
            GameObject[] ballObjects = GameObject.FindGameObjectsWithTag("Ball");
            if (ballObjects.Length > 0)
            {
                ball = ballObjects[0].GetComponent<BallController>();
                Debug.Log($"🔍 Found ball using FindGameObjectsWithTag, found {ballObjects.Length} objects");
            }
        }

        if (ball != null)
        {
            Debug.Log($"🏀 Ball found! Name: {ball.gameObject.name}, Active: {ball.gameObject.activeInHierarchy}");

            // Force enable the GameObject
            ball.gameObject.SetActive(true);

            // Reset position to start
            ball.transform.position = new Vector3(-1.11f, 0f, 0f);

            // Reset physics
            Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.gravityScale = 0f;
                rb.angularVelocity = 0f;
            }

            // Call restart method
            ball.Restart();

            Debug.Log($"✅ Ball enabled and restarted: Active = {ball.gameObject.activeInHierarchy}, Position = {ball.transform.position}");
        }
        else
        {
            Debug.LogError("❌ Could not find BallController with any method!");
            Debug.LogError("🔧 Debug info:");
            Debug.LogError($"   - All GameObjects with 'Ball' tag: {GameObject.FindGameObjectsWithTag("Ball").Length}");

            // List all objects with Ball tag for debugging
            GameObject[] allBallObjects = GameObject.FindGameObjectsWithTag("Ball");
            for (int i = 0; i < allBallObjects.Length; i++)
            {
                Debug.LogError($"   - Ball object {i}: {allBallObjects[i].name}, Active: {allBallObjects[i].activeInHierarchy}");
            }
        }
    }

    public void OnMainMenuButtonClick()
    {
        Debug.Log("Main Menu Button Clicked");
        ShowMainMenu();
        if (gameManager != null)
        {
            gameManager.ReturnToMenu();
        }
    }

    public void OnProfileButtonClick()
    {
        Debug.Log("Profile Button Clicked");
        ShowProfile();
    }

    public void OnLeaderboardButtonClick()
    {
        Debug.Log("Leaderboard Button Clicked");
        ShowLeaderboard();
    }

    public void OnPauseButtonClick()
    {
        if (isPaused)
        {
            // Resume Game
            isPaused = false;
            Time.timeScale = 1f;
            UpdatePauseButtonSprite();
            Debug.Log("Game Resumed");
        }
        else
        {
            // Pause Game
            isPaused = true;
            Time.timeScale = 0f;
            UpdatePauseButtonSprite();
            Debug.Log("Game Paused");
        }

        // Animate pause button with sprite change
        if (pauseButton != null)
        {
            pauseButton.transform.DOShakeRotation(0.2f, 15f, 10, 90, false)
                .SetUpdate(true); // Use unscaled time so animation works when paused
        }
    }

    void UpdatePauseButtonSprite()
    {
        if (pauseButtonImage != null)
        {
            if (isPaused)
            {
                // Game is paused, show resume icon
                pauseButtonImage.sprite = resumeSprite;
            }
            else
            {
                // Game is running, show pause icon
                pauseButtonImage.sprite = pauseSprite;
            }

            // Add a little pulse animation to the sprite change
            if (pauseButtonImage.transform != null)
            {
                pauseButtonImage.transform.DOKill();
                pauseButtonImage.transform.DOScale(1.2f, 0.1f)
                    .SetUpdate(true) // Use unscaled time
                    .SetEase(Ease.OutQuart)
                    .OnComplete(() => {
                        pauseButtonImage.transform.DOScale(1f, 0.1f)
                            .SetUpdate(true)
                            .SetEase(Ease.OutQuart);
                    });
            }
        }
    }

    // Manual button animation test - call this from inspector or code to test
    [ContextMenu("Test All Button Animations")]
    public void TestAllButtonAnimations()
    {
        Debug.Log("🧪 Testing all button animations...");

        Button[] allButtons = { playButton, profileButton, leaderboardButton,
                               playAgainButton, mainMenuButton, pauseButton, dailyTaskButton };

        for (int i = 0; i < allButtons.Length; i++)
        {
            if (allButtons[i] != null)
            {
                Button btn = allButtons[i];
                Vector3 originalScale = btn.transform.localScale;

                // Test animation sequence
                btn.transform.DOKill();
                btn.transform.DOScale(originalScale * buttonScaleAmount, buttonAnimationDuration)
                    .SetDelay(i * 0.1f) // Stagger the animations
                    .SetEase(Ease.OutQuart)
                    .OnComplete(() => {
                        btn.transform.DOScale(originalScale, buttonAnimationDuration)
                            .SetEase(Ease.OutQuart);
                    });
            }
        }
    }

    // Helper Methods
    public bool IsGameplayActive()
    {
        bool dailyTaskPanelActive = (dailyTaskUI != null &&
                                    dailyTaskUI.dailyTaskPanel != null &&
                                    dailyTaskUI.dailyTaskPanel.activeInHierarchy);

        return gameplayUI.activeInHierarchy &&
               !mainMenuUI.activeInHierarchy &&
               !gameOverUI.activeInHierarchy &&
               !profileBox.activeInHierarchy &&
               !leaderboardPanel.activeInHierarchy &&
               !dailyTaskPanelActive;
    }

    public bool IsMainMenuActive()
    {
        return mainMenuUI.activeInHierarchy &&
               !profileBox.activeInHierarchy &&
               !leaderboardPanel.activeInHierarchy;
    }

    public bool IsGameOverActive()
    {
        return gameOverUI.activeInHierarchy;
    }

    public bool IsProfileActive()
    {
        return profileBox.activeInHierarchy;
    }

    public bool IsLeaderboardActive()
    {
        return leaderboardPanel.activeInHierarchy;
    }

    public FlappyQuickballLeaderboard GetLeaderboardManager()
    {
        return leaderboardManager;
    }

    public void RefreshLeaderboard()
    {
        if (leaderboardManager != null && IsLeaderboardActive())
        {
            leaderboardManager.LoadLeaderboard();
            Debug.Log("Leaderboard refreshed!");
        }
    }

    public void UpdateAllScoreDisplays()
    {
        RefreshHighScoreDisplay();

        if (gameManager != null)
        {
            if (IsGameplayActive() && scoreText != null)
            {
                AnimateScoreText(gameManager.currentScore);
            }
        }
    }

    public void RefreshHighScoreDisplay()
    {
        if (gameManager != null)
        {
            int currentHighScore = gameManager.GetHighScore();

            if (highScoreText != null)
            {
                AnimateNumberText(highScoreText, currentHighScore);
                Debug.Log($"🔄 Updated main menu high score display: {currentHighScore}");
            }

            if (IsGameOverActive() && bestScoreText != null)
            {
                AnimateNumberText(bestScoreText, currentHighScore);
                Debug.Log($"🔄 Updated game over high score display: {currentHighScore}");
            }
        }
    }

    public void OnShopButtonClick()
    {
        BackgroundShop shopScript = FindObjectOfType<BackgroundShop>();
        if (shopScript != null)
        {
            shopScript.OpenShop();
        }
    }
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }
}