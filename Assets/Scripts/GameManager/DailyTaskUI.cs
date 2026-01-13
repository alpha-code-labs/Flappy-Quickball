using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class DailyTaskUI : MonoBehaviour
{
    [Header("Task Panel")]
    public GameObject dailyTaskPanel;
    public Transform taskListParent;
    public GameObject taskItemPrefab;

    [Header("Panel Header")]
    public TextMeshProUGUI panelTitleText;
    public TextMeshProUGUI totalCoinsText;
    public Button closeButton;

    private List<GameObject> taskUIItems = new List<GameObject>();

    void Start()
    {
        // Setup close button
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseDailyTaskPanel);
        }

        // Initially hide panel
        if (dailyTaskPanel != null)
        {
            dailyTaskPanel.SetActive(false);
        }
    }

    // MAIN FIX: Always refresh when showing panel
    public void ShowDailyTaskPanel()
    {
        Debug.Log("📋 ShowDailyTaskPanel called");

        if (dailyTaskPanel != null)
        {
            // CRITICAL: Always refresh tasks when opening panel
            dailyTaskPanel.SetActive(true);

            // Force refresh the task list every time we open
            StartCoroutine(RefreshTasksAfterPanelOpen());
        }

        Debug.Log("📋 Daily Task Panel Opened");
    }

    // NEW: Coroutine to ensure proper refresh timing
    IEnumerator RefreshTasksAfterPanelOpen()
    {
        // Wait one frame for panel to be fully active
        yield return null;

        // Refresh everything
        RefreshTaskList();
        UpdatePanelHeader();

        // Wait another frame for UI elements to be created
        yield return null;

        // Force layout refresh
        ForceCleanLayout();

        Debug.Log("✅ Task panel fully refreshed");
    }

    public void CloseDailyTaskPanel()
    {
        if (dailyTaskPanel != null)
        {
            dailyTaskPanel.SetActive(false);
        }

        Debug.Log("📋 Daily Task Panel Closed");
    }

    void RefreshTaskList()
    {
        Debug.Log("🔄 RefreshTaskList called");

        // Check if DailyTaskManager exists
        if (DailyTaskManager.Instance == null)
        {
            Debug.LogError("❌ DailyTaskManager.Instance is NULL!");
            return;
        }

        // Get fresh tasks from manager
        var dailyTasks = DailyTaskManager.Instance.GetDailyTasks();
        Debug.Log($"📊 Retrieved {dailyTasks.Count} tasks from manager");

        // Validate components
        if (taskItemPrefab == null)
        {
            Debug.LogError("❌ taskItemPrefab is NULL!");
            return;
        }

        if (taskListParent == null)
        {
            Debug.LogError("❌ taskListParent is NULL!");
            return;
        }

        // IMPORTANT: Always clear and recreate tasks
        ClearTaskItems();

        if (dailyTasks.Count == 0)
        {
            Debug.LogWarning("⚠️ No daily tasks available!");
            return;
        }

        // Create fresh UI items for each task
        foreach (var task in dailyTasks)
        {
            Debug.Log($"🔨 Creating UI item for: {task.taskName}");
            CreateTaskUIItem(task);
        }

        Debug.Log($"✅ Created {taskUIItems.Count} task UI items");
    }

    void ClearTaskItems()
    {
        Debug.Log("🧹 Clearing existing task items...");

        // Destroy all existing task items
        foreach (var item in taskUIItems)
        {
            if (item != null)
            {
                DestroyImmediate(item);
            }
        }
        taskUIItems.Clear();

        // Also clear any orphaned children in taskListParent
        if (taskListParent != null)
        {
            for (int i = taskListParent.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(taskListParent.GetChild(i).gameObject);
            }
        }

        Debug.Log("✅ All task items cleared");
    }

    void CreateTaskUIItem(DailyTask task)
    {
        if (taskItemPrefab == null || taskListParent == null)
        {
            Debug.LogError("❌ TaskItemPrefab or TaskListParent is null!");
            return;
        }

        // Instantiate task item
        GameObject taskItem = Instantiate(taskItemPrefab, taskListParent);

        // Reset RectTransform for proper layout
        RectTransform taskRect = taskItem.GetComponent<RectTransform>();
        if (taskRect != null)
        {
            taskRect.anchorMin = new Vector2(0, 1);
            taskRect.anchorMax = new Vector2(1, 1);
            taskRect.pivot = new Vector2(0.5f, 1);
            taskRect.anchoredPosition = Vector2.zero;
            taskRect.offsetMin = Vector2.zero;
            taskRect.offsetMax = Vector2.zero;
        }

        // Setup the task item with current data
        TaskItemUI taskItemUI = taskItem.GetComponent<TaskItemUI>();
        if (taskItemUI != null)
        {
            taskItemUI.SetupTask(task);
            Debug.Log($"✅ Setup task item: {task.taskName} (Claimed: {task.isCompleted})");
        }

        taskUIItems.Add(taskItem);
    }

    void UpdatePanelHeader()
    {
        if (DailyTaskManager.Instance == null) return;

        // Update panel title
        if (panelTitleText != null)
        {
            int completedTasks = DailyTaskManager.Instance.GetCompletedTasksCount();
            int totalTasks = DailyTaskManager.Instance.GetDailyTasks().Count;
            panelTitleText.text = $"Daily Tasks ({completedTasks}/{totalTasks})";
        }

        // Update total coins available
        if (totalCoinsText != null)
        {
            int totalCoins = DailyTaskManager.Instance.GetTotalPossibleCoins();
            totalCoinsText.text = $"Total Rewards: {totalCoins} Coins";
        }
    }

    void ForceCleanLayout()
    {
        if (taskListParent == null) return;

        Debug.Log("🧹 Forcing clean layout...");

        // Reset all child RectTransforms
        for (int i = 0; i < taskListParent.childCount; i++)
        {
            Transform child = taskListParent.GetChild(i);
            RectTransform childRect = child.GetComponent<RectTransform>();

            if (childRect != null)
            {
                childRect.anchorMin = new Vector2(0, 1);
                childRect.anchorMax = new Vector2(1, 1);
                childRect.pivot = new Vector2(0.5f, 1);
                childRect.anchoredPosition = Vector2.zero;
                childRect.offsetMin = Vector2.zero;
                childRect.offsetMax = Vector2.zero;
            }
        }

        // Force layout rebuild
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(taskListParent.GetComponent<RectTransform>());

        Debug.Log("✅ Layout cleaned");
    }

    // Public method to refresh panel when tasks are updated
    public void RefreshPanel()
    {
        Debug.Log("🔄 RefreshPanel called");

        if (dailyTaskPanel != null && dailyTaskPanel.activeInHierarchy)
        {
            StartCoroutine(RefreshPanelCoroutine());
        }
        else
        {
            Debug.Log("ℹ️ Panel not active, skipping refresh");
        }
    }

    IEnumerator RefreshPanelCoroutine()
    {
        RefreshTaskList();
        UpdatePanelHeader();

        yield return null;

        ForceCleanLayout();

        Debug.Log("✅ Panel refresh complete");
    }

    // Call this when tasks are updated
    public void OnTaskProgressUpdated()
    {
        RefreshPanel();
    }

    // DEBUG: Check current state
    [ContextMenu("Debug UI State")]
    public void DebugUIState()
    {
        Debug.Log("=== DAILY TASK UI DEBUG ===");
        Debug.Log($"Panel active: {dailyTaskPanel != null && dailyTaskPanel.activeInHierarchy}");
        Debug.Log($"Task items count: {taskUIItems.Count}");
        Debug.Log($"Parent child count: {(taskListParent != null ? taskListParent.childCount : -1)}");
        Debug.Log($"DailyTaskManager exists: {DailyTaskManager.Instance != null}");

        if (DailyTaskManager.Instance != null)
        {
            var tasks = DailyTaskManager.Instance.GetDailyTasks();
            Debug.Log($"Available tasks: {tasks.Count}");
            foreach (var task in tasks)
            {
                Debug.Log($"  - {task.taskName}: Progress {task.currentProgress}/{task.targetValue}, Claimed: {task.isCompleted}");
            }
        }
        Debug.Log("=== END UI DEBUG ===");
    }
}