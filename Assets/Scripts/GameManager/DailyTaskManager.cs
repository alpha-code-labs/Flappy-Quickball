using UnityEngine;
using System;
using System.Collections.Generic;

[System.Serializable]
public class DailyTask
{
    public string taskId;
    public string taskName;
    public string description;
    public int coinReward;
    public bool isCompleted;
    public TaskType taskType;
    public int targetValue;
    public int currentProgress;

    public bool IsCompleted()
    {
        return currentProgress >= targetValue;
    }

    public float GetProgress()
    {
        return (float)currentProgress / targetValue;
    }
}

public enum TaskType
{
    DailyLogin,
    BeatHighScore
}

public class DailyTaskManager : MonoBehaviour
{
    public static DailyTaskManager Instance { get; private set; }

    [Header("Daily Tasks")]
    public List<DailyTask> dailyTasks = new List<DailyTask>();

    private string lastTaskDate;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("✅ DailyTaskManager Instance created");
        }
        else
        {
            Debug.Log("❌ Destroying duplicate DailyTaskManager");
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Debug.Log("🚀 DailyTaskManager Start() called");
        LoadDailyTasks();
        CheckNewDay();
        Debug.Log($"📊 Final task count after Start(): {dailyTasks.Count}");
    }

    void CheckNewDay()
    {
        string today = DateTime.Now.ToString("yyyy-MM-dd");
        Debug.Log($"📅 CheckNewDay - Today: {today}, LastTaskDate: '{lastTaskDate}'");

        if (today != lastTaskDate)
        {
            Debug.Log("🆕 New day detected, generating tasks...");
            GenerateNewDailyTasks();
            lastTaskDate = today;
            SaveDailyTasks();
            Debug.Log("📅 New daily tasks generated!");
        }
        else
        {
            Debug.Log("📅 Same day, keeping existing tasks");
        }
    }

    void GenerateNewDailyTasks()
    {
        Debug.Log($"🔨 GenerateNewDailyTasks called. Current task count: {dailyTasks.Count}");
        Debug.Log($"🔨 LastTaskDate: '{lastTaskDate}'");

        // Always generate tasks if it's a new day or no tasks exist
        dailyTasks.Clear();
        Debug.Log("🧹 Cleared existing tasks");

        // Task 1: Daily Login (Auto-complete)
        var loginTask = new DailyTask
        {
            taskId = "daily_login",
            taskName = "Daily Login",
            description = "Open the game daily",
            coinReward = 5,
            taskType = TaskType.DailyLogin,
            targetValue = 1,
            currentProgress = 1, // Auto-completed
            isCompleted = false
        };
        dailyTasks.Add(loginTask);
        Debug.Log("✅ Added Daily Login task");

        // Task 2: Beat High Score
        var highScoreTask = new DailyTask
        {
            taskId = "beat_high_score",
            taskName = "Beat High Score",
            description = "Beat your current high score",
            coinReward = 10,
            taskType = TaskType.BeatHighScore,
            targetValue = 1,
            currentProgress = 0,
            isCompleted = false
        };
        dailyTasks.Add(highScoreTask);
        Debug.Log("✅ Added Beat High Score task");

        Debug.Log($"✅ Generated {dailyTasks.Count} daily tasks");
    }

    public void UpdateTaskProgress(TaskType taskType, int value)
    {
        Debug.Log($"📊 UpdateTaskProgress called: {taskType}, value: {value}");

        foreach (var task in dailyTasks)
        {
            if (task.taskType == taskType && !task.isCompleted)
            {
                if (taskType == TaskType.BeatHighScore)
                {
                    // For high score tasks, just complete it
                    task.currentProgress = task.targetValue;
                    Debug.Log($"✅ Beat High Score task completed!");
                }
                else
                {
                    // For other tasks, increment progress
                    task.currentProgress = Mathf.Min(task.currentProgress + value, task.targetValue);
                }

                SaveDailyTasks();
                Debug.Log($"📊 Task Progress: {task.taskName} - {task.currentProgress}/{task.targetValue}");
                break;
            }
        }
    }
    public void OnHighScoreBeaten(int newScore, int previousScore)
    {
        Debug.Log($"🏆 OnHighScoreBeaten called: new={newScore}, previous={previousScore}");

        if (newScore > previousScore)
        {
            Debug.Log("🎉 Confirmed: High score was beaten! Updating task...");
            UpdateTaskProgress(TaskType.BeatHighScore, 1);

            // Double-check the task was updated
            foreach (var task in dailyTasks)
            {
                if (task.taskType == TaskType.BeatHighScore)
                {
                    Debug.Log($"📊 Beat High Score task status: {task.currentProgress}/{task.targetValue}, IsCompleted: {task.IsCompleted()}, Claimed: {task.isCompleted}");

                    // Refresh the UI if it's open
                    RefreshTaskUI();
                    break;
                }
            }
        }
        else
        {
            Debug.Log("📊 Score not higher than previous high score");
        }
    }

    public void OnGameEnd(int score, int previousHighScore)
    {
        Debug.Log($"🎮 OnGameEnd called: score={score}, previousHighScore={previousHighScore}");

        // Check if high score was beaten
        if (score > previousHighScore)
        {
            Debug.Log("🎉 High score beaten! Updating task...");
            UpdateTaskProgress(TaskType.BeatHighScore, 1);

            // Debug the task status
            foreach (var task in dailyTasks)
            {
                if (task.taskType == TaskType.BeatHighScore)
                {
                    Debug.Log($"📊 Beat High Score task: {task.currentProgress}/{task.targetValue}, IsCompleted: {task.IsCompleted()}, Claimed: {task.isCompleted}");
                    RefreshTaskUI();
                    break;
                }
            }
        }
        else
        {
            Debug.Log("📊 High score not beaten");
        }
    }

    public List<DailyTask> GetDailyTasks()
    {
        Debug.Log($"📋 GetDailyTasks called, returning {dailyTasks.Count} tasks");
        return new List<DailyTask>(dailyTasks);
    }

    public int GetCompletedTasksCount()
    {
        int count = 0;
        foreach (var task in dailyTasks)
        {
            if (task.isCompleted) count++;
        }
        Debug.Log($"✅ Completed tasks count: {count}");
        return count;
    }

    public int GetTotalPossibleCoins()
    {
        int total = 0;
        foreach (var task in dailyTasks)
        {
            total += task.coinReward;
        }
        Debug.Log($"💰 Total possible coins: {total}");
        return total;
    }

    public void ClaimTaskReward(string taskId)
    {
        Debug.Log($"🎁 ClaimTaskReward called for: {taskId}");

        foreach (var task in dailyTasks)
        {
            if (task.taskId == taskId && task.IsCompleted() && !task.isCompleted)
            {
                task.isCompleted = true;
                CoinManager.Instance?.AddCoins(task.coinReward, $"Task: {task.taskName}");
                SaveDailyTasks();
                Debug.Log($"✅ Task claimed: {task.taskName} - {task.coinReward} coins");
                return;
            }
        }
        Debug.Log($"❌ Could not claim task: {taskId}");
    }

    void SaveDailyTasks()
    {
        Debug.Log($"💾 Saving daily tasks. Date: {lastTaskDate}, Task count: {dailyTasks.Count}");

        PlayerPrefs.SetString("LastTaskDate", lastTaskDate);

        // Save each task's progress
        for (int i = 0; i < dailyTasks.Count; i++)
        {
            var task = dailyTasks[i];
            PlayerPrefs.SetString($"Task_{i}_ID", task.taskId);
            PlayerPrefs.SetInt($"Task_{i}_Progress", task.currentProgress);
            PlayerPrefs.SetInt($"Task_{i}_Completed", task.isCompleted ? 1 : 0);
            Debug.Log($"💾 Saved task {i}: {task.taskId}, Progress: {task.currentProgress}, Completed: {task.isCompleted}");
        }

        PlayerPrefs.SetInt("TaskCount", dailyTasks.Count);
        PlayerPrefs.Save();
        Debug.Log($"💾 Save complete. TaskCount: {dailyTasks.Count}");
    }

    void LoadDailyTasks()
    {
        lastTaskDate = PlayerPrefs.GetString("LastTaskDate", "");
        int taskCount = PlayerPrefs.GetInt("TaskCount", 0);

        Debug.Log($"📂 Loading daily tasks. LastTaskDate: '{lastTaskDate}', TaskCount: {taskCount}");

        // If we have saved tasks, load them
        if (taskCount > 0 && !string.IsNullOrEmpty(lastTaskDate))
        {
            dailyTasks.Clear();

            for (int i = 0; i < taskCount; i++)
            {
                string taskId = PlayerPrefs.GetString($"Task_{i}_ID", "");

                if (!string.IsNullOrEmpty(taskId))
                {
                    DailyTask task = CreateTaskById(taskId);
                    if (task != null)
                    {
                        task.currentProgress = PlayerPrefs.GetInt($"Task_{i}_Progress", 0);
                        task.isCompleted = PlayerPrefs.GetInt($"Task_{i}_Completed", 0) == 1;
                        dailyTasks.Add(task);
                        Debug.Log($"📂 Loaded task: {taskId}, Progress: {task.currentProgress}, Completed: {task.isCompleted}");
                    }
                }
            }

            Debug.Log($"✅ Loaded {dailyTasks.Count} daily tasks from PlayerPrefs");
        }
        else
        {
            Debug.Log("📂 No saved tasks found or empty date");
        }
    }

    DailyTask CreateTaskById(string taskId)
    {
        Debug.Log($"🔨 Creating task by ID: {taskId}");

        switch (taskId)
        {
            case "daily_login":
                return new DailyTask
                {
                    taskId = "daily_login",
                    taskName = "Daily Login",
                    description = "Open the game daily",
                    coinReward = 5,
                    taskType = TaskType.DailyLogin,
                    targetValue = 1,
                    currentProgress = 0,
                    isCompleted = false
                };

            case "beat_high_score":
                return new DailyTask
                {
                    taskId = "beat_high_score",
                    taskName = "Beat High Score",
                    description = "Beat your current high score",
                    coinReward = 10,
                    taskType = TaskType.BeatHighScore,
                    targetValue = 1,
                    currentProgress = 0,
                    isCompleted = false
                };

            default:
                Debug.LogError($"❌ Unknown task ID: {taskId}");
                return null;
        }
    }

    [ContextMenu("Force New Daily Tasks")]
    public void ForceNewTasks()
    {
        Debug.Log("🔄 Force generating new tasks...");
        lastTaskDate = "";
        dailyTasks.Clear();
        // Clear saved data
        PlayerPrefs.DeleteKey("LastTaskDate");
        PlayerPrefs.DeleteKey("TaskCount");
        for (int i = 0; i < 10; i++) // Clear potential saved tasks
        {
            PlayerPrefs.DeleteKey($"Task_{i}_ID");
            PlayerPrefs.DeleteKey($"Task_{i}_Progress");
            PlayerPrefs.DeleteKey($"Task_{i}_Completed");
        }
        PlayerPrefs.Save();
        CheckNewDay();
        Debug.Log($"✅ Force generation complete. Task count: {dailyTasks.Count}");
    }

    [ContextMenu("Debug Current State")]
    public void DebugCurrentState()
    {
        Debug.Log("=== DAILY TASK MANAGER DEBUG ===");
        Debug.Log($"Instance exists: {Instance != null}");
        Debug.Log($"Current task count: {dailyTasks.Count}");
        Debug.Log($"Last task date: '{lastTaskDate}'");
        Debug.Log($"Today's date: '{DateTime.Now.ToString("yyyy-MM-dd")}'");
        Debug.Log($"PlayerPrefs TaskCount: {PlayerPrefs.GetInt("TaskCount", -1)}");
        Debug.Log($"PlayerPrefs LastTaskDate: '{PlayerPrefs.GetString("LastTaskDate", "NONE")}'");

        for (int i = 0; i < dailyTasks.Count; i++)
        {
            var task = dailyTasks[i];
            Debug.Log($"Task {i}: {task.taskName} ({task.taskId}) - Progress: {task.currentProgress}/{task.targetValue}, Completed: {task.isCompleted}");
        }
        Debug.Log("=== END DEBUG ===");
    }


    // Add these methods to your DailyTaskManager class

    [ContextMenu("Reset Daily Task System")]
    public void ResetDailyTaskSystem()
    {
        Debug.Log("🔄 RESETTING DAILY TASK SYSTEM...");

        // Clear current tasks
        dailyTasks.Clear();
        lastTaskDate = "";

        // Clear ALL PlayerPrefs related to daily tasks
        ClearAllTaskPlayerPrefs();

        // Force generate new tasks
        GenerateNewDailyTasks();

        // Set today as the task date
        lastTaskDate = DateTime.Now.ToString("yyyy-MM-dd");

        // Save the new tasks
        SaveDailyTasks();

        Debug.Log($"✅ RESET COMPLETE! Generated {dailyTasks.Count} fresh tasks for today");

        // Refresh UI if it's open
        RefreshTaskUI();
    }

    [ContextMenu("Clear All Task Data")]
    public void ClearAllTaskPlayerPrefs()
    {
        Debug.Log("🧹 Clearing all task PlayerPrefs...");

        // Clear main keys
        PlayerPrefs.DeleteKey("LastTaskDate");
        PlayerPrefs.DeleteKey("TaskCount");

        // Clear all possible task data (clear up to 20 slots to be safe)
        for (int i = 0; i < 20; i++)
        {
            PlayerPrefs.DeleteKey($"Task_{i}_ID");
            PlayerPrefs.DeleteKey($"Task_{i}_Progress");
            PlayerPrefs.DeleteKey($"Task_{i}_Completed");
        }

        PlayerPrefs.Save();
        Debug.Log("✅ All task PlayerPrefs cleared");
    }

    [ContextMenu("Force Refresh UI")]
    public void RefreshTaskUI()
    {
        // Find and refresh the Daily Task UI if it exists
        DailyTaskUI taskUI = FindObjectOfType<DailyTaskUI>();
        if (taskUI != null)
        {
            Debug.Log("🔄 Refreshing Daily Task UI...");
            taskUI.RefreshPanel();
        }
        else
        {
            Debug.Log("ℹ️ Daily Task UI not found or not active");
        }
    }

    // Alternative method to reset just for today
    [ContextMenu("Generate Fresh Tasks for Today")]
    public void GenerateFreshTasksForToday()
    {
        Debug.Log("🆕 Generating fresh tasks for today...");

        // Clear current tasks
        dailyTasks.Clear();

        // Generate new tasks
        GenerateNewDailyTasks();

        // Set today's date
        lastTaskDate = DateTime.Now.ToString("yyyy-MM-dd");

        // Save
        SaveDailyTasks();

        Debug.Log($"✅ Generated {dailyTasks.Count} fresh tasks for today!");

        // Refresh UI
        RefreshTaskUI();
    }
}