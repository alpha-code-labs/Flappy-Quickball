using UnityEngine;
using TMPro;
using System;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance { get; private set; }

    [Header("Coin Settings")]
    public int startingCoins = 0;
    public int dailyLoginReward = 5;
    public int highScoreBeatReward = 10;

    [Header("UI References - Main Menu")]
    public TextMeshProUGUI mainMenuCoinText; // Display in MainMenuUI
    public GameObject coinRewardPopup;
    public TextMeshProUGUI coinRewardText;

    private int currentCoins;
    private string lastLoginDate;

    // Events
    public static event System.Action<int> OnCoinsChanged;
    public static event System.Action<int, string> OnCoinsEarned;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Initialize coins immediately in Awake instead of Start
            LoadCoinData();

            Debug.Log($"✅ CoinManager Instance created with {currentCoins} coins");
        }
        else
        {
            Debug.Log("❌ Destroying duplicate CoinManager");
            Destroy(gameObject);
        }
    }

    void Start()
    {
        //LoadCoinData();
        UpdateCoinDisplay();
        CheckDailyLogin();
    }

    void LoadCoinData()
    {
        currentCoins = PlayerPrefs.GetInt("PlayerCoins", startingCoins);
        lastLoginDate = PlayerPrefs.GetString("LastLoginDate", "");

        Debug.Log($"💰 Coins loaded: {currentCoins}");
    }

    void SaveCoinData()
    {
        PlayerPrefs.SetInt("PlayerCoins", currentCoins);
        PlayerPrefs.SetString("LastLoginDate", lastLoginDate);
        PlayerPrefs.Save();
    }

    public void CheckDailyLogin()
    {
        string today = DateTime.Now.ToString("yyyy-MM-dd");

        if (today != lastLoginDate)
        {
            // Give daily login coins
            AddCoins(dailyLoginReward, "Daily Login Bonus!");
            lastLoginDate = today;
            SaveCoinData();

            Debug.Log($"🎁 Daily login reward: {dailyLoginReward} coins");
        }
        else
        {
            Debug.Log("⏰ Daily reward already claimed today");
        }
    }

    public void AddCoins(int amount, string reason = "")
    {
        currentCoins += amount;
        SaveCoinData();
        UpdateCoinDisplay();

        // Trigger events
        OnCoinsChanged?.Invoke(currentCoins);
        OnCoinsEarned?.Invoke(amount, reason);

        // Show reward popup
        ShowCoinReward(amount, reason);

        Debug.Log($"💰 Added {amount} coins. Total: {currentCoins}. Reason: {reason}");

        // IMPORTANT: Force refresh UI display immediately
        RefreshCoinDisplay();
    }
    public bool SpendCoins(int amount, string reason = "")
    {
        if (currentCoins >= amount)
        {
            currentCoins -= amount;
            SaveCoinData();
            UpdateCoinDisplay();

            OnCoinsChanged?.Invoke(currentCoins);

            Debug.Log($"💸 Spent {amount} coins. Remaining: {currentCoins}. Reason: {reason}");
            return true;
        }
        else
        {
            Debug.Log($"❌ Not enough coins. Need: {amount}, Have: {currentCoins}");
            return false;
        }
    }

    public void CheckHighScoreReward(int newScore, int oldHighScore)
    {
        if (newScore > oldHighScore && oldHighScore > 0)
        {
            AddCoins(highScoreBeatReward, "New High Score!");
            Debug.Log($"🏆 High score beaten! Reward: {highScoreBeatReward} coins");
        }
    }

    void UpdateCoinDisplay()
    {
        // Update MainMenu coin display
        if (mainMenuCoinText != null)
        {
            mainMenuCoinText.text = currentCoins.ToString();
        }

        // Also update UIManager if it exists
        UIManager uiManager = FindObjectOfType<UIManager>();
        if (uiManager != null)
        {
            uiManager.UpdateCoinDisplay(currentCoins);
        }
    }

    void ShowCoinReward(int amount, string reason)
    {
        if (coinRewardPopup != null && coinRewardText != null)
        {
            coinRewardPopup.SetActive(true);
            coinRewardText.text = $"+{amount} Coins\n{reason}";

            // Auto-hide after 2 seconds
            Invoke("HideCoinReward", 2f);
        }
    }

    void HideCoinReward()
    {
        if (coinRewardPopup != null)
        {
            coinRewardPopup.SetActive(false);
        }
    }

    // Public method to refresh coin display when MainMenu is shown
    public void RefreshCoinDisplay()
    {
        UpdateCoinDisplay();
    }

    // Public getters
    public int GetCoins()
    {
        return currentCoins;
    }

    public bool HasEnoughCoins(int amount)
    {
        return currentCoins >= amount;
    }

    // Test methods
    [ContextMenu("Add 10 Test Coins")]
    public void AddTestCoins()
    {
        AddCoins(10, "Test Coins");
    }

    [ContextMenu("Reset Daily Login")]
    public void ResetDailyLogin()
    {
        lastLoginDate = "";
        PlayerPrefs.SetString("LastLoginDate", "");
        Debug.Log("🔄 Daily login reset - you can claim reward again");
    }

    [ContextMenu("Reset All Coins")]
    public void ResetCoins()
    {
        currentCoins = startingCoins;
        SaveCoinData();
        UpdateCoinDisplay();
        Debug.Log("🔄 Coins reset to starting amount");
    }
}