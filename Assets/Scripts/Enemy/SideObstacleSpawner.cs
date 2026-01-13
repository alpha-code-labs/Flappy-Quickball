//using UnityEngine;
//using System.Collections.Generic;

//public class SideObstacleSpawner : MonoBehaviour
//{
//    [Header("Player Image Prefabs")]
//    public GameObject[] playerImagePrefabs; // Assign your 3 player images here

//    [Header("Spawning Settings")]
//    public float spawnX = 8f; // Right side of screen - CHANGE THIS TO 8 in inspector!
//    public float minSpawnY = -3f; // CHANGE THIS TO -3 in inspector!
//    public float maxSpawnY = 3f;  // CHANGE THIS TO 3 in inspector!

//    [Header("References")]
//    public DifficultyManager difficultyManager;

//    private float nextSpawnTime = 0f;
//    private bool isSpawning = false;
//    private bool gameHasStarted = false;
//    private GameManager gameManager;
//    private TutorialManager tutorialManager;
//    private List<GameObject> activeSideObstacles = new List<GameObject>();

//    void Start()
//    {
//        if (difficultyManager == null)
//            difficultyManager = FindObjectOfType<DifficultyManager>();

//        gameManager = FindObjectOfType<GameManager>();
//        tutorialManager = FindObjectOfType<TutorialManager>();

//        // Validate player images
//        if (playerImagePrefabs.Length != 3)
//        {
//            Debug.LogError("SideObstacleSpawner: Please assign exactly 3 player image prefabs!");
//        }
//    }

//    void Update()
//    {
//        // Don't spawn during tutorial
//        if (tutorialManager != null && tutorialManager.IsTutorialActive())
//        {
//            return;
//        }

//        // Check if game has started
//        if (!gameHasStarted)
//        {
//            BallController ball = FindObjectOfType<BallController>();
//            if (ball != null)
//            {
//                Rigidbody2D ballRb = ball.GetComponent<Rigidbody2D>();
//                if (ballRb != null && ballRb.gravityScale > 0f && ballRb.velocity.y > 0.5f)
//                {
//                    gameHasStarted = true;
//                    Debug.Log("Side obstacles ready to spawn!");
//                }
//            }
//        }

//        // Clean up destroyed obstacles from list
//        activeSideObstacles.RemoveAll(obj => obj == null);

//        // Spawn side obstacles
//        if (gameHasStarted && isSpawning && Time.time > nextSpawnTime)
//        {
//            TrySpawnSideObstacle();
//        }
//    }

//    void TrySpawnSideObstacle()
//    {
//        SideObstaclePattern pattern = difficultyManager.GetSideObstaclePattern();

//        // Don't spawn if we have too many active
//        if (activeSideObstacles.Count >= pattern.maxSimultaneous)
//        {
//            return;
//        }

//        // Don't spawn if score is too low (let beginners focus on main obstacles)
//        if (gameManager != null && gameManager.currentScore < 11)
//        {
//            return;
//        }

//        SpawnSideObstacle(pattern);
//    }

//    void SpawnSideObstacle(SideObstaclePattern pattern)
//    {
//        // Choose which player image to spawn
//        int imageIndex = pattern.useRandomImage ?
//            Random.Range(0, playerImagePrefabs.Length) :
//            pattern.specificImageIndex;

//        if (imageIndex >= playerImagePrefabs.Length)
//        {
//            imageIndex = 0; // Fallback
//        }

//        // Random spawn position
//        float spawnY = Random.Range(minSpawnY, maxSpawnY);
//        Vector3 spawnPos = new Vector3(spawnX, spawnY, 0f);

//        // Instantiate the player image
//        GameObject sideObstacle = Instantiate(playerImagePrefabs[imageIndex], spawnPos, Quaternion.identity);

//        // Add or configure movement component
//        SideObstacleMover mover = sideObstacle.GetComponent<SideObstacleMover>();
//        if (mover == null)
//        {
//            mover = sideObstacle.AddComponent<SideObstacleMover>();
//        }
//        mover.SetMovementParams(pattern.moveSpeed, pattern.curveIntensity);

//        // Add to active list
//        activeSideObstacles.Add(sideObstacle);

//        // Set next spawn time
//        nextSpawnTime = Time.time + pattern.spawnRate;

//        Debug.Log($"Spawned side obstacle: {pattern.patternName} - Image {imageIndex}");
//    }

//    public void StartSpawning()
//    {
//        isSpawning = true;
//        nextSpawnTime = Time.time + 2f; // Reduced from 5f to 2f for faster testing
//        Debug.Log("Side obstacle spawning enabled!");
//    }

//    public void StopSpawning()
//    {
//        isSpawning = false;
//        Debug.Log("Side obstacle spawning stopped!");
//    }

//    public void ResetGame()
//    {
//        gameHasStarted = false;
//        isSpawning = false;

//        // Destroy all active side obstacles
//        foreach (GameObject obstacle in activeSideObstacles)
//        {
//            if (obstacle != null)
//            {
//                Destroy(obstacle);
//            }
//        }
//        activeSideObstacles.Clear();

//        Debug.Log("Side obstacle spawner reset!");
//    }

//    public void OnTutorialCompleted()
//    {
//        Debug.Log("Tutorial completed - side obstacles ready!");
//    }
//}



using UnityEngine;
using System.Collections.Generic;

public class SideObstacleSpawner : MonoBehaviour
{
    [Header("Player Image Prefabs")]
    public GameObject[] playerImagePrefabs;

    [Header("Spawning Settings")]
    public float spawnX = 8f;
    public float minSpawnY = -3f;
    public float maxSpawnY = 3f;

    [Header("Bounce Animation Settings")]
    public BounceType bounceType = BounceType.Normal;
    public float bounceHeight = 2f;
    public float bounceDuration = 0.8f;
    public int numberOfBounces = 2;

    [Header("References")]
    public DifficultyManager difficultyManager;

    private float nextSpawnTime = 0f;
    private bool isSpawning = false;
    private bool gameHasStarted = false;
    private GameManager gameManager;
    private TutorialManager tutorialManager;
    private List<GameObject> activeSideObstacles = new List<GameObject>();

    public enum BounceType
    {
        Normal,
        GroundBounce,
        DropBounce
    }

    void Start()
    {
        if (difficultyManager == null)
            difficultyManager = FindObjectOfType<DifficultyManager>();

        gameManager = FindObjectOfType<GameManager>();
        tutorialManager = FindObjectOfType<TutorialManager>();

        if (playerImagePrefabs.Length != 3)
        {
            Debug.LogError("SideObstacleSpawner: Please assign exactly 3 player image prefabs!");
        }
    }

    void Update()
    {
        if (tutorialManager != null && tutorialManager.IsTutorialActive())
        {
            return;
        }

        if (!gameHasStarted)
        {
            BallController ball = FindObjectOfType<BallController>();
            if (ball != null)
            {
                Rigidbody2D ballRb = ball.GetComponent<Rigidbody2D>();
                if (ballRb != null && ballRb.gravityScale > 0f && ballRb.velocity.y > 0.5f)
                {
                    gameHasStarted = true;
                    Debug.Log("Side obstacles ready to spawn!");
                }
            }
        }

        activeSideObstacles.RemoveAll(obj => obj == null);

        if (gameHasStarted && isSpawning && Time.time > nextSpawnTime)
        {
            TrySpawnSideObstacle();
        }
    }

    void TrySpawnSideObstacle()
    {
        SideObstaclePattern pattern = difficultyManager.GetSideObstaclePattern();

        if (activeSideObstacles.Count >= pattern.maxSimultaneous)
        {
            return;
        }

        if (gameManager != null && gameManager.currentScore < 11)
        {
            return;
        }

        SpawnSideObstacle(pattern);
    }

    void SpawnSideObstacle(SideObstaclePattern pattern)
    {
        int imageIndex = pattern.useRandomImage ?
            Random.Range(0, playerImagePrefabs.Length) :
            pattern.specificImageIndex;

        if (imageIndex >= playerImagePrefabs.Length)
        {
            imageIndex = 0;
        }

        float spawnY = Random.Range(minSpawnY, maxSpawnY);
        Vector3 spawnPos = new Vector3(spawnX, spawnY, 0f);

        GameObject sideObstacle = Instantiate(playerImagePrefabs[imageIndex], spawnPos, Quaternion.identity);

        // Add bounce animation based on type
        AddBounceAnimation(sideObstacle, pattern);

        // Disable components that should only work after animation
        DisableComponentsForAnimation(sideObstacle);

        // Add or configure movement component
        SideObstacleMover mover = sideObstacle.GetComponent<SideObstacleMover>();
        if (mover == null)
        {
            mover = sideObstacle.AddComponent<SideObstacleMover>();
        }
        mover.SetMovementParams(pattern.moveSpeed, pattern.curveIntensity);
        mover.enabled = false; // Will be enabled after animation

        activeSideObstacles.Add(sideObstacle);
        nextSpawnTime = Time.time + pattern.spawnRate;

        Debug.Log($"Spawned bouncing side obstacle: {pattern.patternName} - Image {imageIndex}");
    }

    void AddBounceAnimation(GameObject obstacle, SideObstaclePattern pattern)
    {
        // Scale bounce intensity with difficulty
        float difficultyMultiplier = GetDifficultyMultiplier();

        switch (bounceType)
        {
            case BounceType.Normal:
                ObstacleBounceEntrance bounce = obstacle.AddComponent<ObstacleBounceEntrance>();
                bounce.bounceHeight = bounceHeight * difficultyMultiplier;
                bounce.bounceDuration = bounceDuration / difficultyMultiplier;
                bounce.numberOfBounces = numberOfBounces;
                break;

            case BounceType.GroundBounce:
                GroundBounceEntrance groundBounce = obstacle.AddComponent<GroundBounceEntrance>();
                groundBounce.bounceHeight = bounceHeight * difficultyMultiplier;
                groundBounce.bounceDuration = bounceDuration / difficultyMultiplier;
                groundBounce.numberOfBounces = numberOfBounces;
                groundBounce.groundY = minSpawnY - 2f;
                break;

            case BounceType.DropBounce:
                DropBounceEntrance dropBounce = obstacle.AddComponent<DropBounceEntrance>();
                dropBounce.dropHeight = bounceHeight * difficultyMultiplier;
                dropBounce.gravity = 9.8f * difficultyMultiplier;
                break;
        }
    }

    float GetDifficultyMultiplier()
    {
        if (gameManager == null) return 1f;

        int score = gameManager.currentScore;

        if (score <= 10) return 0.8f;      // Slower, lower bounces for beginners
        else if (score <= 25) return 1f;   // Normal bounces
        else if (score <= 50) return 1.3f; // Faster, higher bounces
        else return 1.6f;                  // Very fast, dramatic bounces
    }

    void DisableComponentsForAnimation(GameObject obstacle)
    {
        // Disable collider during animation
        Collider2D col = obstacle.GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }
    }

    public void StartSpawning()
    {
        isSpawning = true;
        nextSpawnTime = Time.time + 2f;
        Debug.Log("Side obstacle spawning enabled!");
    }

    public void StopSpawning()
    {
        isSpawning = false;
        Debug.Log("Side obstacle spawning stopped!");
    }

    public void ResetGame()
    {
        gameHasStarted = false;
        isSpawning = false;

        foreach (GameObject obstacle in activeSideObstacles)
        {
            if (obstacle != null)
            {
                Destroy(obstacle);
            }
        }
        activeSideObstacles.Clear();

        Debug.Log("Side obstacle spawner reset!");
    }

    public void OnTutorialCompleted()
    {
        Debug.Log("Tutorial completed - side obstacles ready!");
    }
}