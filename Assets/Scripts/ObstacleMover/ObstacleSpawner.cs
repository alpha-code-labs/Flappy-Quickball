using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Spawning Settings")]
    public GameObject obstaclePrefab;
    public float spawnX = 2.51f;
    public float obstacleSpacing = 4f;

    [Header("Difficulty")]
    public DifficultyManager difficultyManager;

    private float nextSpawnTime = 0f;
    private bool isSpawning = false;
    private bool gameHasStarted = false;
    private ObstaclePattern currentPattern;
    private GameManager gameManager;
    private bool tutorialCompleted = false;
    private TutorialManager tutorialManager;

    void Start()
    {
        if (difficultyManager == null)
            difficultyManager = FindObjectOfType<DifficultyManager>();

        gameManager = FindObjectOfType<GameManager>();
        tutorialManager = FindObjectOfType<TutorialManager>();
    }

    void Update()
    {
        // Don't start game if tutorial is still active
        if (tutorialManager != null && tutorialManager.IsTutorialActive())
        {
            return; // Wait for tutorial to complete
        }

        // Check if game has started - AFTER tutorial completion
        if (!gameHasStarted)
        {
            BallController ball = FindObjectOfType<BallController>();
            if (ball != null)
            {
                Rigidbody2D ballRb = ball.GetComponent<Rigidbody2D>();
                // Start when ball has gravity AND is moving (tutorial is completed by now)
                if (ballRb != null && ballRb.gravityScale > 0f && ballRb.velocity.y > 0.5f)
                {
                    gameHasStarted = true;
                    Debug.Log("Game started - spawning enabled!");
                }
            }
        }

        // Spawn obstacles after game has started
        if (gameHasStarted && isSpawning && Time.time > nextSpawnTime)
        {
            SpawnObstacle();
        }
    }

    public void OnTutorialCompleted()
    {
        tutorialCompleted = true;
        Debug.Log("Tutorial completed - spawner ready!");
    }

    void SpawnObstacle()
    {
        currentPattern = difficultyManager.GetPatternForCurrentScore();

        float randomVariation = Random.Range(-0.8f, 0.8f);
        float finalY = currentPattern.gapPositionY + randomVariation;
        Vector3 spawnPos = new Vector3(spawnX, finalY, 0f);

        GameObject newObstacle = Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
        ApplyPatternToObstacle(newObstacle, currentPattern);

        float timeToNextSpawn = obstacleSpacing / currentPattern.moveSpeed;
        nextSpawnTime = Time.time + timeToNextSpawn;

        Debug.Log($"Spawned: {currentPattern.patternName} | Gap: {currentPattern.gapSize}");
    }

    void ApplyPatternToObstacle(GameObject obstacle, ObstaclePattern pattern)
    {
        ObstacleMover mover = obstacle.GetComponent<ObstacleMover>();
        if (mover != null)
        {
            mover.moveSpeed = pattern.moveSpeed;
        }

        Transform topStump = obstacle.transform.Find("TopStump");
        Transform bottomStump = obstacle.transform.Find("BottomStump");

        if (topStump != null && bottomStump != null)
        {
            float halfGap = pattern.gapSize / 2f;
            float stumpHeight = 1.5f;

            topStump.localPosition = new Vector3(0, halfGap + stumpHeight, 0);
            bottomStump.localPosition = new Vector3(0, -halfGap - stumpHeight, 0);
        }

        if (pattern.isMovingObstacle)
        {
            MovingObstacle movingScript = obstacle.AddComponent<MovingObstacle>();
            movingScript.movementRange = pattern.movementRange;
            movingScript.movementSpeed = pattern.movementSpeed;
        }
    }

    public void StartSpawning()
    {
        isSpawning = true;
        nextSpawnTime = Time.time + 2f;
        Debug.Log("Spawning enabled - waiting for first tap!");
    }

    public void StopSpawning()
    {
        isSpawning = false;
        Debug.Log("Spawning stopped!");
    }

    public void ResetGame()
    {
        gameHasStarted = false; // CRITICAL: Reset this
        isSpawning = false;
        tutorialCompleted = false; // Reset tutorial state for new game
        Debug.Log("Obstacle spawner FULLY reset - waiting for user input!");
    }
}