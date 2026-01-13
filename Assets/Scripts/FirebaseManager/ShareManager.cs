using UnityEngine;
using System.Collections;

public class ShareManager : MonoBehaviour
{
    [Header("Share Settings")]
    public Texture2D shareImage; // Drag your game banner/logo here
    public string playStoreURL = "https://play.google.com/store/apps/details?id=com.yourcompany.flappyquickball";

    [Header("Coin Reward Settings")]
    public int shareRewardCoins = 5;
    public float animationDuration = 1f;

    [Header("Animation Objects")]
    public GameObject coinPrefab; // Your coin prefab for animation
    public Transform coinStartPosition; // Where coins start (share button area)
    public Transform coinEndPosition; // Where coins go (coin display area)
    public int numberOfCoins = 5; // How many coin objects to animate

    [Header("Audio")]
    public AudioClip coinRewardSound; // Optional coin collection sound

    private bool hasSharedToday = false;

    void Start()
    {
        CheckDailyShareStatus();
    }

    public void ShareGame()
    {
        NativeShare nativeShare = new NativeShare();
        Debug.Log("Share button was clicked!");

        nativeShare.Clear();

        // Set share content
        nativeShare.SetSubject("Flappy Quickball - The Ultimate Cricket Ball Challenge!");
        nativeShare.SetTitle("Flappy Quickball - The Ultimate Cricket Ball Challenge!");
        nativeShare.SetText("Just discovered this amazing Cricket Ball game - Flappy Quickball! It's so addictive! Can you beat my score? Download now!");

        // Add your game banner/logo image
        if (shareImage != null)
        {
            nativeShare.AddFile(shareImage, "flappy_quickball_banner.png");
        }

        nativeShare.SetUrl(playStoreURL);

        // Set callback for when sharing is completed
        nativeShare.SetCallback((result, shareTarget) => {
            if (result == NativeShare.ShareResult.Shared)
            {
                Debug.Log("🎉 Game shared successfully!");
                OnShareSuccess();
            }
            else
            {
                Debug.Log("❌ Share was cancelled or failed");
            }
        });

        nativeShare.Share();
    }

    void OnShareSuccess()
    {
        // Check if user already shared today
        if (hasSharedToday)
        {
            Debug.Log("📅 User already shared today - no reward");
            return;
        }

        // Give coin reward
        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.AddCoins(shareRewardCoins, "Shared Game!");

            // Mark as shared today
            MarkSharedToday();

            // Play coin animation
            StartCoroutine(PlayCoinRewardAnimation());

            Debug.Log($"💰 Rewarded {shareRewardCoins} coins for sharing!");
        }
        else
        {
            Debug.LogError("❌ CoinManager not found!");
        }
    }

    IEnumerator PlayCoinRewardAnimation()
    {
        if (coinPrefab == null || coinStartPosition == null || coinEndPosition == null)
        {
            Debug.LogWarning("⚠️ Coin animation components not assigned!");
            yield break;
        }

        // Play coin sound
        if (coinRewardSound != null)
        {
            AudioSource.PlayClipAtPoint(coinRewardSound, Camera.main.transform.position);
        }

        // Create multiple coins for animation
        for (int i = 0; i < numberOfCoins; i++)
        {
            StartCoroutine(AnimateSingleCoin(i * 0.1f)); // Stagger the coins
        }

        yield return new WaitForSeconds(animationDuration + 0.5f);
        Debug.Log("🪙 Coin animation completed!");
    }

    IEnumerator AnimateSingleCoin(float delay)
    {
        yield return new WaitForSeconds(delay);

        // Create coin at start position
        GameObject coin = Instantiate(coinPrefab, coinStartPosition.position, Quaternion.identity);

        // Animate to end position
        Vector3 startPos = coinStartPosition.position;
        Vector3 endPos = coinEndPosition.position;

        float elapsedTime = 0f;

        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / animationDuration;

            // Smooth curve animation
            progress = Mathf.SmoothStep(0f, 1f, progress);

            // Move coin
            coin.transform.position = Vector3.Lerp(startPos, endPos, progress);

            // Optional: Add some rotation
            coin.transform.Rotate(0, 0, 360 * Time.deltaTime);

            // Optional: Scale effect
            float scale = 1f + Mathf.Sin(progress * Mathf.PI) * 0.2f;
            coin.transform.localScale = Vector3.one * scale;

            yield return null;
        }

        // Destroy coin when animation complete
        Destroy(coin);
    }

    void CheckDailyShareStatus()
    {
        string today = System.DateTime.Now.ToString("yyyy-MM-dd");
        string lastShareDate = PlayerPrefs.GetString("LastShareDate", "");

        hasSharedToday = (today == lastShareDate);

        if (hasSharedToday)
        {
            Debug.Log("📅 User already shared today");
        }
        else
        {
            Debug.Log("📅 User can earn share reward today");
        }
    }

    void MarkSharedToday()
    {
        string today = System.DateTime.Now.ToString("yyyy-MM-dd");
        PlayerPrefs.SetString("LastShareDate", today);
        PlayerPrefs.Save();
        hasSharedToday = true;

        Debug.Log("📅 Marked as shared today");
    }

    // Public method to check if user can get share reward
    public bool CanGetShareReward()
    {
        return !hasSharedToday;
    }

    // Optional: Reset for testing
    [ContextMenu("Reset Daily Share")]
    public void ResetDailyShare()
    {
        PlayerPrefs.DeleteKey("LastShareDate");
        hasSharedToday = false;
        Debug.Log("🔄 Daily share reset - can earn reward again");
    }
}