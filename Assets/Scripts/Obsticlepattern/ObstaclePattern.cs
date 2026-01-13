using UnityEngine;

[System.Serializable]
public class ObstaclePattern
{
    [Header("Pattern Settings")]
    public string patternName;
    public float gapSize = 10f;
    public float gapPositionY = 0f;
    public float moveSpeed = 2f;
    public float spawnDelay = 3f;
    public bool isMovingObstacle = false;
    public float movementRange = 1f;
    public float movementSpeed = 1f;

    [Header("Formation Settings")]
    public int obstacleCount = 1; // NEW: How many obstacles to spawn
    public float formationSpacing = 3f; // NEW: Distance between obstacles

    public ObstaclePattern(string name, float gap, float posY, float speed, float delay, bool moving = false, int count = 1, float spacing = 0f)
    {
        patternName = name;
        gapSize = gap;
        gapPositionY = posY;
        moveSpeed = speed;
        spawnDelay = delay;
        isMovingObstacle = moving;
        movementRange = 1f;
        movementSpeed = 1f;
        obstacleCount = count;
        formationSpacing = spacing;
    }
}