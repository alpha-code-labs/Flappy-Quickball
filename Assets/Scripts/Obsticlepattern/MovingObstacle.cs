using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    [Header("Movement Settings")]
    public float movementRange = 1f;
    public float movementSpeed = 1f;

    private Vector3 startPosition;
    private float time;

    void Start()
    {
        startPosition = transform.position;
        time = Random.Range(0f, Mathf.PI * 2f);
    }

    void Update()
    {
        // Sine wave movement up and down
        time += Time.deltaTime * movementSpeed;
        float offsetY = Mathf.Sin(time) * movementRange;

        Vector3 newPosition = startPosition + Vector3.up * offsetY;
        transform.position = new Vector3(transform.position.x, newPosition.y, newPosition.z);
    }
}