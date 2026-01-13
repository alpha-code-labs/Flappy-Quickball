using UnityEngine;
using TMPro;
using DG.Tweening;

public class AchievementManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject achievementPanel;
    public TextMeshProUGUI achievementTextTMP;

    [Header("Animation Settings")]
    public float animationDuration = 1f;
    public float displayDuration = 3f;

    private GameManager gameManager;
    private int[] achievementMilestones = { 10, 25, 50, 75, 100, 150, 200, 300, 500 };
    private bool[] achievementsUnlocked;
    private int lastScore = 0; // Track last score to detect resets

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        achievementsUnlocked = new bool[achievementMilestones.Length];

        if (achievementPanel != null)
        {
            achievementPanel.SetActive(false);
        }
    }

    void Update()
    {
        if (gameManager != null)
        {
            // Auto-detect game restart (score went down)
            if (gameManager.currentScore < lastScore)
            {
                ResetAchievements();
                Debug.Log("Game restart detected - achievements reset!");
            }
            lastScore = gameManager.currentScore;

            // Check for achievements during gameplay
            if (!gameManager.isGameOver)
            {
                CheckForAchievements(gameManager.currentScore);
            }
        }
    }

    void CheckForAchievements(int currentScore)
    {
        for (int i = 0; i < achievementMilestones.Length; i++)
        {
            if (currentScore >= achievementMilestones[i] && !achievementsUnlocked[i])
            {
                achievementsUnlocked[i] = true;
                ShowAchievement(achievementMilestones[i]);
                break;
            }
        }
    }

    void ShowAchievement(int milestone)
    {
        string achievementMessage = GetAchievementMessage(milestone);

        // Only use TextMeshPro now
        if (achievementTextTMP != null)
            achievementTextTMP.text = achievementMessage;


        AudioManager.PlayAchievementSound();

        achievementPanel.SetActive(true);
        AnimateAchievement();

        Debug.Log($"🏆 Achievement: {achievementMessage}");
    }

    void AnimateAchievement()
    {
        // Use TextMeshPro transform
        Transform textTransform = achievementTextTMP.transform;

        textTransform.localScale = Vector3.zero;
        achievementPanel.GetComponent<CanvasGroup>().alpha = 0f;

        Sequence achievementSequence = DOTween.Sequence();

        achievementSequence.Append(achievementPanel.GetComponent<CanvasGroup>().DOFade(1f, 0.3f));
        achievementSequence.Join(textTransform.DOScale(1.2f, 0.5f).SetEase(Ease.OutBounce));
        achievementSequence.Append(textTransform.DOScale(1f, 0.3f).SetEase(Ease.InOutQuad));
        achievementSequence.Append(textTransform.DOScale(1.1f, 0.4f).SetEase(Ease.InOutSine).SetLoops(4, LoopType.Yoyo));
        achievementSequence.AppendInterval(displayDuration);
        achievementSequence.Append(textTransform.DOScale(0f, 0.4f).SetEase(Ease.InBack));
        achievementSequence.Join(achievementPanel.GetComponent<CanvasGroup>().DOFade(0f, 0.4f));

        achievementSequence.OnComplete(() => {
            achievementPanel.SetActive(false);
        });
    }

    string GetAchievementMessage(int milestone)
    {
        switch (milestone)
        {
            case 10:
                return "<color=green>TEN UP!</color>\nGreat start!";
            case 25:
                return "<color=blue>QUARTER CENTURY!</color>\nYou're improving!";
            case 50:
                return "<color=yellow>HALF CENTURY!</color>\nExcellent batting!\nGo for 100!";
            case 75:
                return "<color=orange>THREE QUARTER!</color>\nSo close to century!";
            case 100:
                return "<color=red>CENTURY!</color>\nOutstanding innings!\nLegendary performance!";
            case 150:
                return "<color=purple>150 UP!</color>\nIncredible skill!";
            case 200:
                return "<color=cyan>DOUBLE CENTURY!</color>\nYou're a cricket master!";
            case 300:
                return "<color=magenta>TRIPLE CENTURY!</color>\nLegendary performance!";
            case 500:
                return "<color=white>CRICKET LEGEND!</color>\nYou are UNSTOPPABLE!";
            default:
                return "<color=white>MILESTONE!</color>\nWell played!";
        }
    }

    public void ResetAchievements()
    {
        for (int i = 0; i < achievementsUnlocked.Length; i++)
        {
            achievementsUnlocked[i] = false;
        }
        Debug.Log("All achievements reset!");
    }
}