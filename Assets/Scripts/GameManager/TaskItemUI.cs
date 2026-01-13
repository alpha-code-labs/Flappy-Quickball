using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TaskItemUI : MonoBehaviour
{
    [Header("Task Item Components")]
    public TextMeshProUGUI taskNameText;
    public TextMeshProUGUI taskDescriptionText;
    public TextMeshProUGUI progressText;
    public TextMeshProUGUI rewardText;
    public Button claimButton;
    public Image taskIcon;
    public Slider progressSlider;
    public GameObject completedIcon;

    private DailyTask currentTask;

    public void SetupTask(DailyTask task)
    {
        currentTask = task;

        // Set task name
        if (taskNameText != null)
        {
            taskNameText.text = task.taskName;
        }

        // Set task description
        if (taskDescriptionText != null)
        {
            taskDescriptionText.text = task.description;
        }

        // Set reward text
        if (rewardText != null)
        {
            rewardText.text = $"+{task.coinReward} Coins";
        }

        // Set progress
        UpdateProgress();

        // Set task icon based on type
        SetTaskIcon(task.taskType);

        // Setup claim button
        if (claimButton != null)
        {
            claimButton.onClick.RemoveAllListeners();
            claimButton.onClick.AddListener(() => ClaimTask(task));

            // Enable/disable button based on completion
            claimButton.interactable = task.IsCompleted() && !task.isCompleted;

            // Update button text
            TextMeshProUGUI buttonText = claimButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                if (task.isCompleted)
                {
                    buttonText.text = "CLAIMED";
                }
                else if (task.IsCompleted())
                {
                    buttonText.text = "CLAIM";
                }
                else
                {
                    buttonText.text = "PENDING";
                }
            }
        }

        // Show/hide completed icon
        if (completedIcon != null)
        {
            completedIcon.SetActive(task.isCompleted);
        }
    }

    void UpdateProgress()
    {
        if (currentTask == null) return;

        // Update progress text
        if (progressText != null)
        {
            if (currentTask.isCompleted)
            {
                progressText.text = "COMPLETED!";
                progressText.color = Color.green;
            }
            else if (currentTask.taskType == TaskType.DailyLogin)
            {
                progressText.text = currentTask.IsCompleted() ? "Ready to Claim!" : "Login Required";
                progressText.color = currentTask.IsCompleted() ? Color.blue : Color.gray;
            }
            else if (currentTask.taskType == TaskType.BeatHighScore)
            {
                progressText.text = currentTask.IsCompleted() ? "Ready to Claim!" : "Beat Your High Score";
                progressText.color = currentTask.IsCompleted() ? Color.blue : Color.gray;
            }
            else
            {
                progressText.text = $"{currentTask.currentProgress}/{currentTask.targetValue}";
                progressText.color = currentTask.IsCompleted() ? Color.blue : Color.white;
            }
        }

        // Update progress slider
        if (progressSlider != null)
        {
            progressSlider.value = currentTask.GetProgress();
        }
    }

    void SetTaskIcon(TaskType taskType)
    {
        if (taskIcon == null) return;

        // Set different colors based on task type
        switch (taskType)
        {
            case TaskType.DailyLogin:
                taskIcon.color = Color.yellow;
                break;
            case TaskType.BeatHighScore:
                taskIcon.color = Color.green;
                break;
            default:
                taskIcon.color = Color.white;
                break;
        }
    }

    public void ClaimTask(DailyTask task)
    {
        if (task.IsCompleted() && !task.isCompleted)
        {
            // Use DailyTaskManager to claim the task
            DailyTaskManager.Instance?.ClaimTaskReward(task.taskId);

            // Update UI
            SetupTask(task);

            // Refresh the entire panel
            DailyTaskUI taskUI = FindObjectOfType<DailyTaskUI>();
            if (taskUI != null)
            {
                taskUI.RefreshPanel();
            }

            Debug.Log($"✅ Task claimed: {task.taskName} - {task.coinReward} coins");
        }
        else
        {
            Debug.Log("❌ Task cannot be claimed - not completed or already claimed");
        }
    }
}