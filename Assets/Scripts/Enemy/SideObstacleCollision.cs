using UnityEngine;

public class SideObstacleCollision : MonoBehaviour
{
    [Header("Collision Settings")]
    public string ballTag = "Ball"; // Tag of your ball

    private bool hasCollided = false;

    void Start()
    {
        // Ensure this obstacle has a collider
        if (GetComponent<Collider2D>() == null)
        {
            // Add a circle collider if none exists
            CircleCollider2D collider = gameObject.AddComponent<CircleCollider2D>();
            collider.isTrigger = true; // Make it a trigger for smoother detection
        }

        // Ensure the collider is set as trigger
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasCollided) return; // Prevent multiple collisions

        if (other.CompareTag(ballTag))
        {
            hasCollided = true;
            HandleCollision();
        }
    }

    void HandleCollision()
    {
        Debug.Log("Ball hit side obstacle!");

        // Find and destroy the ball using Die() method
        BallController ballController = FindObjectOfType<BallController>();
        if (ballController != null)
        {
            ballController.Die(); // ADD THIS LINE - this will stop the ball immediately
            Debug.Log("Ball destroyed after side obstacle collision!");
        }

        // Play crash sound (Die() already plays it, but this ensures it)
        AudioManager.PlayCrashSound();

        // Find and trigger game over
        GameManager gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            gameManager.GameOver();
        }
        else
        {
            Debug.LogError("GameManager not found for side obstacle collision!");
        }

        // Destroy this obstacle
        Destroy(gameObject);
    }
}