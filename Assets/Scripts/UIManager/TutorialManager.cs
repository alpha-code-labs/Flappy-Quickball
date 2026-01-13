using UnityEngine;
using TMPro;
using DG.Tweening;

public class TutorialManager : MonoBehaviour
{
    [Header("Tutorial UI")]
    public GameObject tutorialPanel;
    public RectTransform handImage;
    public TextMeshProUGUI tutorialText;

    [Header("Animation Settings")]
    public float handAnimationDuration = 1f;
    public float handMoveDistance = 50f;

    private bool tutorialCompleted = false;
    private bool inputProcessed = false; // NEW: Prevent double input processing

    void Start()
    {
        tutorialCompleted = false;
        inputProcessed = false;

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            AnimateHand();
        }

        Debug.Log("TutorialManager started - tutorial panel active");
    }

    void Update()
    {
        // Only check for input if tutorial is active and we haven't processed input yet
        if (!tutorialCompleted && !inputProcessed && IsInGameplayMode() && Input.GetMouseButtonDown(0))
        {
            inputProcessed = true; // Prevent processing input again this frame
            CompleteTutorial();
        }
    }

    void AnimateHand()
    {
        if (handImage != null)
        {
            Sequence handSequence = DOTween.Sequence();
            handSequence.Append(handImage.DOScale(1.2f, handAnimationDuration * 0.3f).SetEase(Ease.OutQuad));
            handSequence.Append(handImage.DOScale(1f, handAnimationDuration * 0.7f).SetEase(Ease.InQuad));
            handSequence.Join(handImage.DOAnchorPosY(handImage.anchoredPosition.y + handMoveDistance, handAnimationDuration * 0.3f).SetEase(Ease.OutQuad));
            handSequence.Append(handImage.DOAnchorPosY(handImage.anchoredPosition.y, handAnimationDuration * 0.7f).SetEase(Ease.InQuad));
            handSequence.SetLoops(-1, LoopType.Restart);
        }
    }

    public void CompleteTutorial()
    {
        tutorialCompleted = true;

        // Hide tutorial panel
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(false);
        }

        // Stop hand animation
        if (handImage != null)
        {
            handImage.DOKill();
            handImage.localScale = Vector3.one;
        }

        // Make ball jump immediately
        BallController ball = FindObjectOfType<BallController>();
        if (ball != null)
        {
            ball.TutorialJump();
        }

        NotifyTutorialComplete();
        Debug.Log("Tutorial completed - ball jumped, tutorial hidden!");
    }

    void NotifyTutorialComplete()
    {
        ObstacleSpawner spawner = FindObjectOfType<ObstacleSpawner>();
        if (spawner != null)
        {
            spawner.OnTutorialCompleted();
        }
    }

    public bool IsTutorialActive()
    {
        return !tutorialCompleted;
    }

    // Check if we're in gameplay mode
    bool IsInGameplayMode()
    {
        UIManager uiManager = FindObjectOfType<UIManager>();
        if (uiManager != null)
        {
            return uiManager.IsGameplayActive();
        }

        GameObject gameplayUI = GameObject.Find("GameplayUI");
        return gameplayUI != null && gameplayUI.activeInHierarchy;
    }

    public void ShowTutorial()
    {
        tutorialCompleted = false;
        inputProcessed = false; // Reset input processing flag

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
        }

        AnimateHand();
        Debug.Log("Tutorial shown - waiting for first tap");
    }

    public void ResetTutorial()
    {
        tutorialCompleted = false;
        inputProcessed = false; // Reset input processing flag
        ShowTutorial();
        Debug.Log("Tutorial reset and shown again");
    }
}