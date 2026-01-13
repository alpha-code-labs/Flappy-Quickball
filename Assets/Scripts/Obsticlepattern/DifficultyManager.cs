using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    [Header("Difficulty Tiers")]
    private ObstaclePattern[] beginnerPatterns;
    private ObstaclePattern[] intermediatePatterns;
    private ObstaclePattern[] advancedPatterns;
    private ObstaclePattern[] expertPatterns;

    [Header("Side Obstacle Patterns")]
    private SideObstaclePattern[] intermediateSidePatterns;
    private SideObstaclePattern[] advancedSidePatterns;
    private SideObstaclePattern[] expertSidePatterns;

    private GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        InitializePatterns();
        InitializeSidePatterns();

        Debug.Log("All patterns initialized!");
    }

    void InitializePatterns()
    {
        // BEGINNER PATTERNS (Score 0-10) - Start with 7, slow speed
        beginnerPatterns = new ObstaclePattern[]
        {
            new ObstaclePattern("Easy Center", 7f, 0f, 2f, 0f),
            new ObstaclePattern("Easy High", 7f, 0.5f, 2f, 0f),
            new ObstaclePattern("Easy Low", 7f, -0.5f, 2f, 0f),
            new ObstaclePattern("Very Easy", 7f, 0f, 1.8f, 0f)
        };

        // INTERMEDIATE PATTERNS (Score 11-25) - Decrease to 6-6.5
        intermediatePatterns = new ObstaclePattern[]
        {
            new ObstaclePattern("Medium Center", 6.5f, 0f, 2.4f, 0f),
            new ObstaclePattern("Medium High", 6.2f, 1f, 2.4f, 0f),
            new ObstaclePattern("Medium Low", 6.2f, -1f, 2.4f, 0f),
            new ObstaclePattern("Fast Easy", 6.5f, 0f, 2.6f, 0f),
            new ObstaclePattern("Variable Position", 6f, 0f, 2.4f, 0f)
        };

        // ADVANCED PATTERNS (Score 26-50) - Decrease to 5-5.5
        advancedPatterns = new ObstaclePattern[]
        {
            new ObstaclePattern("Small Center", 5.5f, 0f, 2.8f, 0f),
            new ObstaclePattern("Small High", 5.2f, 1.5f, 2.8f, 0f),
            new ObstaclePattern("Small Low", 5.2f, -1.5f, 2.8f, 0f),
            new ObstaclePattern("Fast Medium", 5.5f, 0f, 3f, 0f),
            new ObstaclePattern("Quick Succession", 5f, 0f, 2.8f, 0f),
            new ObstaclePattern("Small Gap", 4.8f, 0f, 2.8f, 0f)
        };

        // EXPERT PATTERNS (Score 51+) - Decrease to 4-4.5
        expertPatterns = new ObstaclePattern[]
        {
            new ObstaclePattern("Moving Easy", 4.5f, 0f, 3.2f, 0f, true),
            new ObstaclePattern("Moving Hard", 4.2f, 0f, 3.2f, 0f, true),
            new ObstaclePattern("Fast Tiny", 4f, 0f, 3.4f, 0f),
            new ObstaclePattern("Extreme Challenge", 3.8f, 0f, 3.4f, 0f),
            new ObstaclePattern("Moving Variable", 4.3f, 0f, 3.2f, 0f, true),
            new ObstaclePattern("Speed Demon", 4f, 0f, 3.6f, 0f)
        };
    }

    void InitializeSidePatterns()
    {
        // INTERMEDIATE SIDE PATTERNS (Score 11-25) - Easy introduction
        intermediateSidePatterns = new SideObstaclePattern[]
        {
            new SideObstaclePattern("Gentle Player 1", 2.5f, 0.8f, 8f, 1, true),
            new SideObstaclePattern("Slow Curve", 2.2f, 1f, 10f, 1, true),
            new SideObstaclePattern("Easy Wave", 2.8f, 0.6f, 9f, 1, true)
        };

        // ADVANCED SIDE PATTERNS (Score 26-50) - Medium challenge
        advancedSidePatterns = new SideObstaclePattern[]
        {
            new SideObstaclePattern("Medium Player", 3.2f, 1.2f, 6f, 1, true),
            new SideObstaclePattern("Double Trouble", 3f, 1f, 7f, 2, true),
            new SideObstaclePattern("Fast Curve", 3.5f, 1.4f, 5f, 1, true),
            new SideObstaclePattern("Specific Player 1", 3f, 1.1f, 6.5f, 1, false, 0),
            new SideObstaclePattern("Wavy Challenge", 3.3f, 1.6f, 6f, 1, true)
        };

        // EXPERT SIDE PATTERNS (Score 51+) - High challenge
        expertSidePatterns = new SideObstaclePattern[]
        {
            new SideObstaclePattern("Fast Multi", 4f, 1.8f, 4f, 2, true),
            new SideObstaclePattern("Extreme Curve", 4.2f, 2.2f, 3.5f, 1, true),
            new SideObstaclePattern("Triple Threat", 3.8f, 1.5f, 5f, 3, true),
            new SideObstaclePattern("Speed Demon Side", 4.5f, 2f, 3f, 1, true),
            new SideObstaclePattern("Chaos Mode", 4f, 2.5f, 4.5f, 2, true),
            new SideObstaclePattern("Specific Player 2", 4.1f, 1.9f, 3.8f, 1, false, 1),
            new SideObstaclePattern("Ultimate Challenge", 4.3f, 2.8f, 4f, 2, true)
        };
    }

    public ObstaclePattern GetPatternForCurrentScore()
    {
        if (gameManager == null) return beginnerPatterns[0];

        int score = gameManager.currentScore;
        ObstaclePattern[] currentPatterns;

        // Determine difficulty tier
        if (score <= 10)
        {
            currentPatterns = beginnerPatterns;
        }
        else if (score <= 25)
        {
            currentPatterns = intermediatePatterns;
        }
        else if (score <= 50)
        {
            currentPatterns = advancedPatterns;
        }
        else
        {
            currentPatterns = expertPatterns;
        }

        // Add transition logic (mix difficulties near boundaries)
        if (score >= 8 && score <= 10 && Random.Range(0f, 1f) < 0.3f)
        {
            currentPatterns = intermediatePatterns;
        }
        else if (score >= 23 && score <= 25 && Random.Range(0f, 1f) < 0.3f)
        {
            currentPatterns = advancedPatterns;
        }
        else if (score >= 48 && score <= 50 && Random.Range(0f, 1f) < 0.3f)
        {
            currentPatterns = expertPatterns;
        }

        // Randomly select pattern from appropriate tier
        int randomIndex = Random.Range(0, currentPatterns.Length);
        return currentPatterns[randomIndex];
    }

    public SideObstaclePattern GetSideObstaclePattern()
    {
        if (gameManager == null)
        {
            // Return a safe default for beginners (no side obstacles)
            return new SideObstaclePattern("None", 0f, 0f, 999f, 0, true);
        }

        int score = gameManager.currentScore;
        SideObstaclePattern[] currentSidePatterns;

        // No side obstacles for beginners
        if (score <= 10)
        {
            return new SideObstaclePattern("None", 0f, 0f, 999f, 0, true);
        }
        else if (score <= 25)
        {
            currentSidePatterns = intermediateSidePatterns;
        }
        else if (score <= 50)
        {
            currentSidePatterns = advancedSidePatterns;
        }
        else
        {
            currentSidePatterns = expertSidePatterns;
        }

        // Randomly select pattern
        int randomIndex = Random.Range(0, currentSidePatterns.Length);
        return currentSidePatterns[randomIndex];
    }

    public string GetCurrentDifficultyName()
    {
        if (gameManager == null) return "BEGINNER";

        int score = gameManager.currentScore;

        if (score <= 10) return "BEGINNER";
        else if (score <= 25) return "INTERMEDIATE";
        else if (score <= 50) return "ADVANCED";
        else return "EXPERT";
    }
}