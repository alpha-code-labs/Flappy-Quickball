using UnityEngine;

public class CloudMover : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 1f; // Speed of cloud movement

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Move cloud left continuously
        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
    }

    public void SetSpeed(float speed)
    {
        moveSpeed = speed;
    }
}