using UnityEngine;
using System.Collections.Generic;

public class AdvancedEnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    public GameObject[] enemyPrefabs; // Your 3 player images

    [Header("Spawn Points")]
    public Transform spawnPoint; // Where enemies start
    public Transform endPoint;   // Where enemies end

    [Header("Activation Settings")]
    public int activationScore = 30; // Score needed to start spawning
    public float spawnRate = 8f;     // Time between spawns
    public int maxActiveEnemies = 2; // Maximum enemies on screen

    [Header("Movement Patterns")]
    [SerializeField] private EnemyPattern[] easyPatterns;

    private GameManager gameManager;
    private BallController ballController; // Cache the ball reference
    private List<GameObject> activeEnemies = new List<GameObject>();
    private float nextSpawnTime = 0f;
    private bool canSpawn = false;

    [System.Serializable]
    public class EnemyPattern
    {
        public string patternName;
        public EnemyMovementType movementType;
        public float moveSpeed;
        public int specificEnemyIndex = -1; // -1 for random, 0-2 for specific enemy

        public EnemyPattern(string name, EnemyMovementType type, float speed)
        {
            patternName = name;
            movementType = type;
            moveSpeed = speed;
            specificEnemyIndex = -1;
        }
    }

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        ballController = FindObjectOfType<BallController>(); // Cache ball reference
        InitializePatterns();

        // Set default spawn points if not assigned
        if (spawnPoint == null)
        {
            GameObject spawn = new GameObject("SpawnPoint");
            spawn.transform.position = new Vector3(8f, 0f, 0f);
            spawnPoint = spawn.transform;
        }

        if (endPoint == null)
        {
            GameObject end = new GameObject("EndPoint");
            end.transform.position = new Vector3(-8f, 0f, 0f);
            endPoint = end.transform;
        }
    }

    void InitializePatterns()
    {
        // ONLY EASY PATTERNS - Straight movement with varying speeds
        easyPatterns = new EnemyPattern[]
        {
            new EnemyPattern("Easy Straight Slow", EnemyMovementType.Straight, 1.5f),    // Very slow
            new EnemyPattern("Easy Straight Medium", EnemyMovementType.Straight, 2f),    // Slow
            new EnemyPattern("Easy Straight Fast", EnemyMovementType.Straight, 2.5f),    // Medium
            new EnemyPattern("Easy Straight Faster", EnemyMovementType.Straight, 3f),    // Faster
            new EnemyPattern("Easy Straight Quick", EnemyMovementType.Straight, 3.5f)    // Quick
        };
    }

    void Update()
    {
        // GAME OVER DETECTION - Multiple safety checks
        bool gameOver = false;

        // Method 1: Check GameManager isGameOver flag
        if (gameManager != null && gameManager.isGameOver)
        {
            gameOver = true;
            Debug.Log("🛑 Game over detected via GameManager.isGameOver");
        }

        // Method 2: Check if ball is inactive (disabled)
        if (ballController != null && !ballController.gameObject.activeInHierarchy)
        {
            gameOver = true;
            Debug.Log("🛑 Game over detected via ball inactive");
        }

        // If game is over, stop everything
        if (gameOver)
        {
            if (canSpawn)
            {
                canSpawn = false;
                Debug.Log("🛑 Advanced enemy spawning stopped - Game Over detected!");
            }
            return; // Don't process any spawning logic
        }

        // Check if we should start spawning
        if (!canSpawn && gameManager != null && gameManager.currentScore >= activationScore)
        {
            canSpawn = true;
            nextSpawnTime = Time.time + 5f; // Longer initial delay
            Debug.Log($"Advanced enemies activated at score {activationScore}!");
        }

        // Clean up destroyed enemies
        activeEnemies.RemoveAll(enemy => enemy == null);

        // Spawn new enemies
        if (canSpawn && Time.time >= nextSpawnTime && activeEnemies.Count < maxActiveEnemies)
        {
            SpawnAdvancedEnemy();
        }
    }

    void SpawnAdvancedEnemy()
    {
        // EXTRA SAFETY CHECK - Don't spawn if game is over or ball is inactive
        if (gameManager != null && gameManager.isGameOver)
        {
            Debug.Log("🚫 Spawn cancelled - Game is over");
            canSpawn = false;
            return;
        }

        if (ballController != null && !ballController.gameObject.activeInHierarchy)
        {
            Debug.Log("🚫 Spawn cancelled - Ball is inactive");
            canSpawn = false;
            return;
        }

        // Choose pattern based on current score/difficulty
        EnemyPattern pattern = GetPatternForCurrentDifficulty();

        // Choose enemy prefab
        int enemyIndex = pattern.specificEnemyIndex >= 0 ?
            pattern.specificEnemyIndex :
            Random.Range(0, enemyPrefabs.Length);

        if (enemyIndex >= enemyPrefabs.Length)
            enemyIndex = 0;

        // Spawn enemy at spawn point
        GameObject enemy = Instantiate(enemyPrefabs[enemyIndex], spawnPoint.position, Quaternion.identity);

        // Setup movement component
        AdvancedEnemyMover mover = enemy.GetComponent<AdvancedEnemyMover>();
        if (mover == null)
        {
            mover = enemy.AddComponent<AdvancedEnemyMover>();
        }

        // Configure movement parameters (only straight movement)
        mover.SetMovementParams(pattern.movementType, pattern.moveSpeed, spawnPoint.position, endPoint.position);

        // Add to active list
        activeEnemies.Add(enemy);

        // Set next spawn time
        nextSpawnTime = Time.time + spawnRate;

        Debug.Log($"✅ Spawned advanced enemy: {pattern.patternName} - Speed: {pattern.moveSpeed}");
    }

    EnemyPattern GetPatternForCurrentDifficulty()
    {
        if (gameManager == null) return easyPatterns[0];

        int score = gameManager.currentScore;

        // Simple progression - just use different speed patterns based on score
        if (score < 40)
        {
            // Use slower patterns for lower scores
            return easyPatterns[Random.Range(0, 2)]; // Slow and medium speeds
        }
        else if (score < 60)
        {
            // Use medium speed patterns
            return easyPatterns[Random.Range(1, 4)]; // Medium to faster speeds
        }
        else
        {
            // Use all patterns including fastest ones
            return easyPatterns[Random.Range(0, easyPatterns.Length)];
        }
    }

    public void RemoveActiveEnemy(GameObject enemy)
    {
        activeEnemies.Remove(enemy);
    }

    public void ResetSpawner()
    {
        canSpawn = false;
        nextSpawnTime = 0f;

        // Destroy all active enemies immediately
        foreach (GameObject enemy in activeEnemies)
        {
            if (enemy != null)
            {
                Destroy(enemy);
            }
        }
        activeEnemies.Clear();

        Debug.Log("🛑 Advanced enemy spawner reset - all enemies destroyed!");
    }

    // Called when game ends or resets
    public void StopSpawning()
    {
        canSpawn = false;
        nextSpawnTime = 0f;

        // IMMEDIATELY destroy all active enemies when stopping
        foreach (GameObject enemy in activeEnemies)
        {
            if (enemy != null)
            {
                Destroy(enemy);
            }
        }
        activeEnemies.Clear();

        Debug.Log("🛑 Advanced enemy spawning stopped and all enemies destroyed!");
    }
}