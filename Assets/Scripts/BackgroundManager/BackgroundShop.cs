using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BackgroundShop : MonoBehaviour
{
    [Header("Shop Panel")]
    public GameObject shopPanel;

    [Header("Background Buttons")]
    public Button[] backgroundButtons;

    [Header("Button Texts")]
    public TextMeshProUGUI[] buttonTexts;

    [Header("Coin Display")]
    public TextMeshProUGUI coinDisplayText;

    [Header("Close Button")]
    public Button closeButton;

    private int updateRetryCount = 0;
    private const int maxRetries = 10;

    void Start()
    {
        // Setup button listeners
        for (int i = 0; i < backgroundButtons.Length; i++)
        {
            int backgroundIndex = i;
            backgroundButtons[i].onClick.AddListener(() => OnBackgroundButtonClick(backgroundIndex));
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseShop);
        }

        // Try to update shop display with retry mechanism
        TryUpdateShopDisplay();
    }

    void OnEnable()
    {
        // Reset retry count when panel is enabled
        updateRetryCount = 0;
        TryUpdateShopDisplay();
    }

    void TryUpdateShopDisplay()
    {
        if (AreManagersReady())
        {
            UpdateShopDisplay();
            Debug.Log("✅ Shop display updated successfully");
        }
        else
        {
            updateRetryCount++;
            if (updateRetryCount <= maxRetries)
            {
                Debug.LogWarning($"⚠️ Managers not ready, retry {updateRetryCount}/{maxRetries}");
                Invoke(nameof(TryUpdateShopDisplay), 0.1f * updateRetryCount); // Increasing delay
            }
            else
            {
                Debug.LogError("❌ Managers failed to initialize after maximum retries");
                HandleManagersNotReady();
            }
        }
    }

    bool AreManagersReady()
    {
        bool coinManagerReady = CoinManager.Instance != null;
        bool backgroundManagerReady = BackgroundManager.Instance != null;

        if (!coinManagerReady)
            Debug.LogWarning("⚠️ CoinManager.Instance is null");
        if (!backgroundManagerReady)
            Debug.LogWarning("⚠️ BackgroundManager.Instance is null");

        return coinManagerReady && backgroundManagerReady;
    }

    void HandleManagersNotReady()
    {
        // Fallback: Show shop with basic state
        if (coinDisplayText != null)
        {
            coinDisplayText.text = "0";
        }

        for (int i = 0; i < backgroundButtons.Length && i < buttonTexts.Length; i++)
        {
            if (buttonTexts[i] != null)
            {
                buttonTexts[i].text = "Loading...";
            }
            if (backgroundButtons[i] != null)
            {
                backgroundButtons[i].interactable = false;
            }
        }
    }

    public void OpenShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(true);
            updateRetryCount = 0; // Reset retry count
            TryUpdateShopDisplay();
        }
    }

    public void CloseShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }
    }

    void OnBackgroundButtonClick(int backgroundIndex)
    {
        if (!AreManagersReady())
        {
            Debug.LogError("❌ Managers not ready for button click");
            return;
        }

        bool isPurchased = BackgroundManager.Instance.IsBackgroundPurchased(backgroundIndex);

        if (isPurchased)
        {
            BackgroundManager.Instance.SelectBackground(backgroundIndex);
            UpdateShopDisplay();
            Debug.Log($"Selected background {backgroundIndex}");
        }
        else
        {
            if (BackgroundManager.Instance.PurchaseBackground(backgroundIndex))
            {
                BackgroundManager.Instance.SelectBackground(backgroundIndex);
                UpdateShopDisplay();
                Debug.Log($"Purchased and selected background {backgroundIndex}");
            }
            else
            {
                Debug.Log("Not enough coins!");
            }
        }
    }

    void UpdateShopDisplay()
    {
        // This should only be called when managers are confirmed ready
        if (!AreManagersReady())
        {
            Debug.LogError("❌ UpdateShopDisplay called but managers not ready!");
            return;
        }

        // Update coin display
        if (coinDisplayText != null)
        {
            coinDisplayText.text = CoinManager.Instance.GetCoins().ToString();
        }

        // Update button states
        for (int i = 0; i < backgroundButtons.Length && i < buttonTexts.Length; i++)
        {
            if (backgroundButtons[i] == null || buttonTexts[i] == null)
            {
                Debug.LogWarning($"⚠️ Button or text component is null at index {i}");
                continue;
            }

            int backgroundIndex = i;
            bool isPurchased = BackgroundManager.Instance.IsBackgroundPurchased(backgroundIndex);
            bool isSelected = BackgroundManager.Instance.GetCurrentBackgroundIndex() == backgroundIndex;

            if (isPurchased)
            {
                if (isSelected)
                {
                    buttonTexts[i].text = "Selected";
                    backgroundButtons[i].interactable = false;
                }
                else
                {
                    buttonTexts[i].text = "Select";
                    backgroundButtons[i].interactable = true;
                }
            }
            else
            {
                int price = BackgroundManager.Instance.GetBackgroundPrice(backgroundIndex);
                buttonTexts[i].text = $"Buy ({price})";
                backgroundButtons[i].interactable = CoinManager.Instance.HasEnoughCoins(price);
            }
        }
    }

    // Public method for external updates
    public void RefreshShop()
    {
        if (gameObject.activeInHierarchy && shopPanel != null && shopPanel.activeInHierarchy)
        {
            TryUpdateShopDisplay();
        }
    }

    [ContextMenu("Debug Shop Status")]
    public void DebugShopStatus()
    {
        Debug.Log("=== BACKGROUND SHOP DEBUG ===");
        Debug.Log($"CoinManager.Instance: {(CoinManager.Instance != null ? "EXISTS" : "NULL")}");
        Debug.Log($"BackgroundManager.Instance: {(BackgroundManager.Instance != null ? "EXISTS" : "NULL")}");

        if (CoinManager.Instance != null)
        {
            Debug.Log($"Current coins: {CoinManager.Instance.GetCoins()}");
        }

        Debug.Log($"Shop panel active: {(shopPanel != null ? shopPanel.activeInHierarchy.ToString() : "NULL")}");
        Debug.Log($"Background buttons: {backgroundButtons?.Length ?? 0}");
        Debug.Log($"Button texts: {buttonTexts?.Length ?? 0}");
        Debug.Log($"Update retry count: {updateRetryCount}");
        Debug.Log("=== END DEBUG ===");
    }


    [ContextMenu("Debug Purchase Status")]
    public void DebugPurchaseStatus()
    {
        Debug.Log("=== PURCHASE DEBUG ===");

        if (CoinManager.Instance != null)
        {
            Debug.Log($"Current coins: {CoinManager.Instance.GetCoins()}");
        }

        if (BackgroundManager.Instance != null)
        {
            for (int i = 0; i < 4; i++)
            {
                bool isPurchased = BackgroundManager.Instance.IsBackgroundPurchased(i);
                int price = BackgroundManager.Instance.GetBackgroundPrice(i);
                string name = BackgroundManager.Instance.GetBackgroundName(i);

                Debug.Log($"Background {i} ({name}): Price={price}, Purchased={isPurchased}");

                // Check PlayerPrefs directly
                string purchaseKey = $"Background_Purchased_{i}";
                int playerPrefValue = PlayerPrefs.GetInt(purchaseKey, 0);
                Debug.Log($"  PlayerPref '{purchaseKey}' = {playerPrefValue}");
            }
        }

        Debug.Log("=== END DEBUG ===");
    }
}