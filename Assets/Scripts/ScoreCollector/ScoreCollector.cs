using UnityEngine;

public class ScoreCollector : MonoBehaviour
{
    private bool hasScored = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        // Check for Ball tag instead of name
        if (other.gameObject.CompareTag("Ball") && !hasScored)
        {
            hasScored = true;
            AudioManager.PlayScoreSound();

            // Tell GameManager to add score
            GameManager gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null)
            {
                gameManager.AddScore();
            }

            Debug.Log("SCORE! +1 Point");
        }
    }
}