using UnityEngine;

public class BackgroundManager : MonoBehaviour
{
    public static BackgroundManager Instance { get; private set; }

    [Header("Background Objects")]
    public SpriteRenderer backgroundRenderer; // Your current background object

    [Header("Background Sprites")]
    public Sprite[] backgroundSprites; // Assign your 3 background images here
                                       // Index 0 = Free background (bg2 - your current one)
                                       // Index 1 = 300 coin background 
                                       // Index 2 = 400 coin background
                                       // Index 3 = 500 coin background (if you have 4 total)

    [Header("Background Info")]
    public int[] backgroundPrices = { 0, 300, 400, 500 }; // Prices for each background
    public string[] backgroundNames = { "Default", "Sunset", "Night", "Galaxy" }; // Names for each background

    private int currentBackgroundIndex = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        LoadCurrentBackground();
        ApplyBackground(currentBackgroundIndex);
    }

    public void ApplyBackground(int backgroundIndex)
    {
        if (backgroundIndex >= 0 && backgroundIndex < backgroundSprites.Length)
        {
            if (backgroundRenderer != null)
            {
                backgroundRenderer.sprite = backgroundSprites[backgroundIndex];
                currentBackgroundIndex = backgroundIndex;
                SaveCurrentBackground();
                Debug.Log($"🎨 Applied background: {GetBackgroundName(backgroundIndex)}");
            }
        }
        else
        {
            Debug.LogError($"❌ Invalid background sprite index: {backgroundIndex}. Available sprites: {backgroundSprites.Length}");
        }
    }

    public bool IsBackgroundPurchased(int backgroundIndex)
    {
        if (backgroundIndex == 0) return true; // First background is always free

        string purchaseKey = $"Background_Purchased_{backgroundIndex}";
        return PlayerPrefs.GetInt(purchaseKey, 0) == 1;
    }

    public bool PurchaseBackground(int backgroundIndex)
    {
        if (backgroundIndex == 0) return true; // Free background

        // Check if backgroundIndex is valid
        if (backgroundIndex >= backgroundPrices.Length)
        {
            Debug.LogError($"❌ Invalid background index: {backgroundIndex}. Max index: {backgroundPrices.Length - 1}");
            return false;
        }

        if (IsBackgroundPurchased(backgroundIndex))
        {
            Debug.Log("Background already purchased!");
            return true;
        }

        int price = backgroundPrices[backgroundIndex];

        if (CoinManager.Instance.SpendCoins(price, $"Purchased {backgroundNames[backgroundIndex]} Background"))
        {
            // Mark as purchased
            string purchaseKey = $"Background_Purchased_{backgroundIndex}";
            PlayerPrefs.SetInt(purchaseKey, 1);
            PlayerPrefs.Save();

            Debug.Log($"✅ Purchased background: {backgroundNames[backgroundIndex]} for {price} coins");
            return true;
        }
        else
        {
            Debug.Log($"❌ Not enough coins to purchase {backgroundNames[backgroundIndex]}");
            return false;
        }
    }

    public void SelectBackground(int backgroundIndex)
    {
        if (IsBackgroundPurchased(backgroundIndex))
        {
            ApplyBackground(backgroundIndex);
            Debug.Log($"🎨 Selected background: {backgroundNames[backgroundIndex]}");
        }
        else
        {
            Debug.Log($"❌ Background {backgroundNames[backgroundIndex]} not purchased yet!");
        }
    }

    public int GetBackgroundPrice(int backgroundIndex)
    {
        if (backgroundIndex >= 0 && backgroundIndex < backgroundPrices.Length)
        {
            return backgroundPrices[backgroundIndex];
        }
        return 0;
    }

    public string GetBackgroundName(int backgroundIndex)
    {
        if (backgroundIndex >= 0 && backgroundIndex < backgroundNames.Length)
        {
            return backgroundNames[backgroundIndex];
        }
        return "Unknown";
    }

    public int GetCurrentBackgroundIndex()
    {
        return currentBackgroundIndex;
    }

    void SaveCurrentBackground()
    {
        PlayerPrefs.SetInt("CurrentBackground", currentBackgroundIndex);
        PlayerPrefs.Save();
    }

    void LoadCurrentBackground()
    {
        currentBackgroundIndex = PlayerPrefs.GetInt("CurrentBackground", 0);
    }

    // Debug methods
    [ContextMenu("Reset All Purchases")]
    public void ResetAllPurchases()
    {
        for (int i = 1; i < backgroundPrices.Length; i++)
        {
            PlayerPrefs.DeleteKey($"Background_Purchased_{i}");
        }
        PlayerPrefs.Save();
        Debug.Log("🔄 All background purchases reset");
    }
}