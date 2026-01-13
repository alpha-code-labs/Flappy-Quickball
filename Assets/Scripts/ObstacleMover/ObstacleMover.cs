using UnityEngine;

public class ObstacleMover : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 3f;
    public float destroyX = -10f;

    void Update()
    {
        // Move obstacle left
        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);

        // Destroy when off-screen
        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
            Debug.Log("Obstacle Destroyed");
        }
    }
}