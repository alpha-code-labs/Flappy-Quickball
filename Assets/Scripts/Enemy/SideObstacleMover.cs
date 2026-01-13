using UnityEngine;

public class SideObstacleMover : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 3f;
    public float curveIntensity = 1f;

    private Vector3 startPosition;
    private float timeAlive = 0f;
    private Camera mainCamera;
    private float leftBoundary;

    void Start()
    {
        startPosition = transform.position;
        mainCamera = Camera.main;

        // Calculate left boundary (off-screen)
        if (mainCamera != null)
        {
            leftBoundary = mainCamera.ScreenToWorldPoint(new Vector3(0, 0, 0)).x - 2f;
        }
        else
        {
            leftBoundary = -10f; // Fallback
        }
    }

    void Update()
    {
        timeAlive += Time.deltaTime;

        // Move left
        float newX = startPosition.x - (moveSpeed * timeAlive);

        // Apply curve (sine wave)
        float curveOffset = Mathf.Sin(timeAlive * 2f) * curveIntensity;
        float newY = startPosition.y + curveOffset;

        transform.position = new Vector3(newX, newY, transform.position.z);

        // Destroy when off-screen
        if (transform.position.x < leftBoundary)
        {
            Destroy(gameObject);
        }
    }

    public void SetMovementParams(float speed, float curve)
    {
        moveSpeed = speed;
        curveIntensity = curve;
    }
}