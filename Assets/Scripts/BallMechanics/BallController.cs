using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("Jump Settings")]
    public float jumpForce = 400f;
    public float maxFallSpeed = -8f;

    [Header("Ball State")]
    public bool isActive = true;

    // Private variables
    private Rigidbody2D rb;
    private bool isDead = false;
    private Vector3 startPosition = new Vector3(-1.11f, 0f, 0f);

    // Cached instances for performance
    private GameManager gameManager;
    private UIManager uiManager;
    private TutorialManager tutorialManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        gameManager = FindObjectOfType<GameManager>();
        uiManager = FindObjectOfType<UIManager>();
        tutorialManager = FindObjectOfType<TutorialManager>();

        transform.position = startPosition;
        rb.gravityScale = 0f;
        rb.velocity = Vector2.zero;

        Debug.Log("Cricket Ball Ready!");
    }

    void Update()
    {
        // Only process input during gameplay
        if (Input.GetMouseButtonDown(0) && !isDead && CanJump() && IsInGameplayState())
        {
            HandleInput();
        }

        // Limit falling speed
        if (rb.velocity.y < maxFallSpeed)
        {
            rb.velocity = new Vector2(rb.velocity.x, maxFallSpeed);
        }

        // Keep ball visible on screen
        if (transform.position.y < -10f)
        {
            Die();
        }
    }

    void HandleInput()
    {
        // Check if tutorial is active
        if (tutorialManager != null && tutorialManager.IsTutorialActive())
        {
            // Tutorial will handle this input - don't do anything here
            Debug.Log("Tutorial is handling input");
            return;
        }

        // Normal gameplay jump
        Jump();
    }

    public bool IsBallActive()
    {
        return gameObject.activeInHierarchy;
    }

    public void ForceEnable()
    {
        if (!gameObject.activeInHierarchy)
        {
            gameObject.SetActive(true);
            Debug.Log("🔄 Ball force-enabled");
        }
    }

    void Jump()
    {
        // Enable gravity on first jump
        if (rb.gravityScale == 0f)
        {
            rb.gravityScale = 1.5f;
            Debug.Log("Game Started - Gravity Enabled!");
        }

        rb.velocity = Vector2.zero;
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Force);
        AudioManager.PlayJumpSound();

        Debug.Log($"Ball Jumped! Velocity: {rb.velocity.y}");
    }

    // Called directly by tutorial
    public void TutorialJump()
    {
        Debug.Log("=== TUTORIAL JUMP START ===");
        Debug.Log($"Before Jump - Position: {transform.position}, Velocity: {rb.velocity}, Gravity: {rb.gravityScale}");

        // IMPORTANT: Ensure ball is at exact starting position
        transform.position = startPosition;

        // CRITICAL: Reset all physics completely
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;

        // Force a physics update to settle any accumulated forces
        Physics2D.SyncTransforms();

        // Enable gravity first (same as regular jump)
        if (rb.gravityScale == 0f)
        {
            rb.gravityScale = 1.5f;
            Debug.Log("Tutorial: Gravity enabled");
        }

        // Wait a tiny bit for physics to settle, then apply force
        StartCoroutine(DelayedTutorialJump());
    }

    // Separate method to ensure clean jump
    System.Collections.IEnumerator DelayedTutorialJump()
    {
        // Wait one physics frame for everything to settle
        yield return new WaitForFixedUpdate();

        // Apply the EXACT same force as regular jump
        rb.velocity = Vector2.zero; // Extra safety
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Force);

        // Play sound
        AudioManager.PlayJumpSound();

        Debug.Log($"Tutorial Jump Applied - Force: {jumpForce}, Final Velocity: {rb.velocity}");
        Debug.Log("=== TUTORIAL JUMP END ===");
    }

    // Check if we're in gameplay state
    bool IsInGameplayState()
    {
        if (uiManager != null)
        {
            return uiManager.IsGameplayActive();
        }

        // Fallback check
        GameObject gameplayUI = GameObject.Find("GameplayUI");
        return gameplayUI != null && gameplayUI.activeInHierarchy;
    }

    public void Die()
    {
        isDead = true;
        rb.velocity = Vector2.zero;
        rb.gravityScale = 0f;
        AudioManager.PlayCrashSound();
        AdvancedEnemySpawner enemySpawner = FindObjectOfType<AdvancedEnemySpawner>();
        if (enemySpawner != null)
        {
            enemySpawner.StopSpawning();
            Debug.Log("🛑 Ball death: Advanced enemy spawning stopped!");
        }
        if (gameManager != null)
        {
            gameManager.GameOver();
        }

        Debug.Log("Ball Died!");
    }

    public void Restart()
    {
        isDead = false;
        rb.gravityScale = 0f;
        rb.velocity = Vector2.zero;
        transform.position = startPosition;

        // IMPORTANT: Re-enable the ball if it was disabled
        gameObject.SetActive(true);

        // Refresh manager references
        RefreshManagerReferences();

        Debug.Log("Ball Restarted and Re-enabled!");
    }





    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name.Contains("Stump"))
        {
            Die();
            Debug.Log("COLLISION! Game Over!");
        }

        if (collision.gameObject.name == "TopBarrier" ||
            collision.gameObject.name == "BottomBarrier")
        {

            AdvancedEnemySpawner enemySpawner = FindObjectOfType<AdvancedEnemySpawner>();
            if (enemySpawner != null)
            {
                enemySpawner.StopSpawning();
                Debug.Log("🛑 Barrier collision: Advanced enemy spawning stopped!");
            }
            // Set ball as dead and stop physics
            isDead = true;
            rb.velocity = Vector2.zero;
            rb.gravityScale = 0f;

            // Call GameOver
            if (gameManager != null)
            {
                gameManager.GameOver();
            }

            // Play crash sound
            AudioManager.PlayCrashSound();

            // Hide the ball (looks like it's destroyed but can be reused)
            gameObject.SetActive(false);

            Debug.Log("BARRIER HIT! Ball disabled!");
        }
    }

    bool CanJump()
    {
        if (gameManager != null && gameManager.isGameOver)
            return false;

        if (uiManager != null)
        {
            return uiManager.IsGameplayActive();
        }

        return true;
    }

    public void RefreshManagerReferences()
    {
        gameManager = FindObjectOfType<GameManager>();
        uiManager = FindObjectOfType<UIManager>();
        tutorialManager = FindObjectOfType<TutorialManager>();

        Debug.Log("Ball manager references refreshed");
    }


}