using UnityEngine;
using System.Collections.Generic;

public class CloudSpawner : MonoBehaviour
{
    [Header("Cloud Prefabs")]
    public GameObject[] cloudPrefabs; // Assign your 2 cloud images here

    [Header("Spawning Settings")]
    public float spawnX = 10f; // Right side of screen (adjust based on your camera)
    public float minSpawnY = 2f; // Top area of screen for clouds
    public float maxSpawnY = 5f; // Even higher for variety

    [Header("Movement Settings")]
    public float minCloudSpeed = 0.5f; // Slow movement
    public float maxCloudSpeed = 1.2f; // Slightly faster for variety

    [Header("Timing Settings")]
    public float minSpawnInterval = 8f; // Minimum seconds between clouds
    public float maxSpawnInterval = 15f; // Maximum seconds between clouds

    [Header("Cloud Settings")]
    public int maxActiveClouds = 4; // Maximum clouds on screen at once

    private float nextSpawnTime = 0f;
    private List<GameObject> activeClouds = new List<GameObject>();
    private Camera mainCamera;
    private float leftBoundary;

    void Start()
    {
        mainCamera = Camera.main;

        // Calculate left boundary (off-screen)
        if (mainCamera != null)
        {
            leftBoundary = mainCamera.ScreenToWorldPoint(new Vector3(0, 0, 0)).x - 3f;
        }
        else
        {
            leftBoundary = -12f; // Fallback
        }

        // Set first spawn time
        nextSpawnTime = Time.time + Random.Range(2f, 5f);

        // Validate cloud prefabs
        if (cloudPrefabs.Length == 0)
        {
            Debug.LogError("CloudSpawner: Please assign cloud prefabs!");
        }

        Debug.Log("Cloud spawner initialized!");
    }

    void Update()
    {
        // Clean up destroyed clouds from list
        activeClouds.RemoveAll(cloud => cloud == null);

        // Check if it's time to spawn a new cloud
        if (Time.time > nextSpawnTime && activeClouds.Count < maxActiveClouds)
        {
            SpawnCloud();
        }

        // Move existing clouds and destroy off-screen ones
        for (int i = activeClouds.Count - 1; i >= 0; i--)
        {
            if (activeClouds[i] != null)
            {
                // Check if cloud is off-screen
                if (activeClouds[i].transform.position.x < leftBoundary)
                {
                    Destroy(activeClouds[i]);
                    activeClouds.RemoveAt(i);
                }
            }
        }
    }

    void SpawnCloud()
    {
        // Choose random cloud prefab
        int cloudIndex = Random.Range(0, cloudPrefabs.Length);
        GameObject cloudPrefab = cloudPrefabs[cloudIndex];

        // Random spawn position in sky area
        float spawnY = Random.Range(minSpawnY, maxSpawnY);
        Vector3 spawnPos = new Vector3(spawnX, spawnY, 0f);

        // Instantiate cloud
        GameObject newCloud = Instantiate(cloudPrefab, spawnPos, Quaternion.identity);

        // Add cloud mover component
        CloudMover mover = newCloud.GetComponent<CloudMover>();
        if (mover == null)
        {
            mover = newCloud.AddComponent<CloudMover>();
        }

        // Set random speed for this cloud
        float cloudSpeed = Random.Range(minCloudSpeed, maxCloudSpeed);
        mover.SetSpeed(cloudSpeed);

        // Add to active clouds list
        activeClouds.Add(newCloud);

        // Set next spawn time
        float nextInterval = Random.Range(minSpawnInterval, maxSpawnInterval);
        nextSpawnTime = Time.time + nextInterval;

        Debug.Log($"Spawned cloud {cloudIndex} at {spawnPos} with speed {cloudSpeed:F1}");
    }

    // Optional: Call this to clear all clouds (useful for game reset)
    public void ClearAllClouds()
    {
        foreach (GameObject cloud in activeClouds)
        {
            if (cloud != null)
            {
                Destroy(cloud);
            }
        }
        activeClouds.Clear();
        Debug.Log("All clouds cleared!");
    }
}