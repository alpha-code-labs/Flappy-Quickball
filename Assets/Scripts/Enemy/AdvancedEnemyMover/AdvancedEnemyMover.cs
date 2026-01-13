using UnityEngine;
using System.Collections;

public enum EnemyMovementType
{
    Straight,
    Curvy,
    ZigZag
}

public class AdvancedEnemyMover : MonoBehaviour
{
    [Header("Movement Settings")]
    public EnemyMovementType movementType = EnemyMovementType.Straight;
    public float moveSpeed = 5f;
    public Vector3 spawnPoint;
    public Vector3 endPoint;

    [Header("Curvy Movement Settings")]
    public float curveAmplitude = 2f;
    public float curveFrequency = 2f;

    [Header("ZigZag Movement Settings")]
    public float zigZagAmplitude = 1.5f;
    public float zigZagFrequency = 3f;
    public bool randomZigZag = false;

    private Vector3 currentTarget;
    private float journeyProgress = 0f;
    private float totalDistance;
    private Vector3 baseDirection;
    private float zigZagTimer = 0f;
    private int zigZagDirection = 1;
    private bool movementActive = false;

    void Start()
    {
        Initialize();
    }

    public void Initialize()
    {
        transform.position = spawnPoint;
        totalDistance = Vector3.Distance(spawnPoint, endPoint);
        baseDirection = (endPoint - spawnPoint).normalized;
        journeyProgress = 0f;
        zigZagTimer = 0f;
        zigZagDirection = 1;

        // Start moving immediately - no bounce animation
        movementActive = true;
    }

    void Update()
    {
        if (!movementActive) return;

        MoveEnemy();

        // Destroy if reached end or went too far
        if (journeyProgress >= 1f || Vector3.Distance(transform.position, spawnPoint) > totalDistance * 1.5f)
        {
            DestroyEnemy();
        }
    }

    void MoveEnemy()
    {
        journeyProgress += (moveSpeed / totalDistance) * Time.deltaTime;

        switch (movementType)
        {
            case EnemyMovementType.Straight:
                MoveStraight();
                break;
            case EnemyMovementType.Curvy:
                MoveCurvy();
                break;
            case EnemyMovementType.ZigZag:
                MoveZigZag();
                break;
        }
    }

    void MoveStraight()
    {
        Vector3 targetPosition = Vector3.Lerp(spawnPoint, endPoint, journeyProgress);
        transform.position = targetPosition;
    }

    void MoveCurvy()
    {
        // Base position along the straight line
        Vector3 basePosition = Vector3.Lerp(spawnPoint, endPoint, journeyProgress);

        // Calculate perpendicular direction for wave motion
        Vector3 perpendicular = Vector3.Cross(baseDirection, Vector3.forward).normalized;

        // Add sine wave motion
        float waveOffset = Mathf.Sin(journeyProgress * Mathf.PI * curveFrequency) * curveAmplitude;
        Vector3 finalPosition = basePosition + (perpendicular * waveOffset);

        transform.position = finalPosition;
    }

    void MoveZigZag()
    {
        // Base position along the straight line
        Vector3 basePosition = Vector3.Lerp(spawnPoint, endPoint, journeyProgress);

        // Calculate perpendicular direction for zig-zag motion
        Vector3 perpendicular = Vector3.Cross(baseDirection, Vector3.forward).normalized;

        // Update zig-zag timer and direction
        zigZagTimer += Time.deltaTime * zigZagFrequency;

        if (randomZigZag)
        {
            // Random zig-zag changes
            if (zigZagTimer >= 1f)
            {
                zigZagDirection = Random.Range(0, 2) == 0 ? -1 : 1;
                zigZagTimer = 0f;
            }
        }
        else
        {
            // Regular zig-zag pattern
            if (zigZagTimer >= 1f)
            {
                zigZagDirection *= -1;
                zigZagTimer = 0f;
            }
        }

        // Apply zig-zag offset
        float zigZagOffset = zigZagDirection * zigZagAmplitude;
        Vector3 finalPosition = basePosition + (perpendicular * zigZagOffset);

        transform.position = finalPosition;
    }

    void DestroyEnemy()
    {
        // Remove from spawner's active list if possible
        AdvancedEnemySpawner spawner = FindObjectOfType<AdvancedEnemySpawner>();
        if (spawner != null)
        {
            spawner.RemoveActiveEnemy(gameObject);
        }

        Destroy(gameObject);
    }

    public void SetMovementParams(EnemyMovementType type, float speed, Vector3 spawn, Vector3 end)
    {
        movementType = type;
        moveSpeed = speed;
        spawnPoint = spawn;
        endPoint = end;
        Initialize();
    }

    public void SetCurvyParams(float amplitude, float frequency)
    {
        curveAmplitude = amplitude;
        curveFrequency = frequency;
    }

    public void SetZigZagParams(float amplitude, float frequency, bool random = false)
    {
        zigZagAmplitude = amplitude;
        zigZagFrequency = frequency;
        randomZigZag = random;
    }
}