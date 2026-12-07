using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    public GameObject customerPrefab;
    public Transform[] spawnPoints;
    public Transform customersParent;

    public TapperScoreManager scoreManager;

    public float initialSpawnInterval = 2f;
    public float minSpawnInterval = 0.5f;

    public float initialCustomerSpeed = 1.5f;
    public float maxCustomerSpeed = 3.5f;

    public int maxDifficultyScore = 500;

    private float spawnTimer;

    void Update()
    {
        float difficulty = Mathf.Clamp01(
            (float)scoreManager.CurrentScore / maxDifficultyScore
        );

        float currentInterval = Mathf.Lerp(
            initialSpawnInterval,
            minSpawnInterval,
            difficulty
        );

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= currentInterval)
        {
            SpawnCustomer();
            spawnTimer = 0f;
        }
    }

    void SpawnCustomer()
    {
        int randomLane = Random.Range(0, spawnPoints.Length);

        float difficulty = Mathf.Clamp01(
            (float)scoreManager.CurrentScore / maxDifficultyScore
        );

        float currentSpeed = Mathf.Lerp(
            initialCustomerSpeed,
            maxCustomerSpeed,
            difficulty
        );

        GameObject newCustomer = Instantiate(
            customerPrefab,
            spawnPoints[randomLane].position,
            Quaternion.identity,
            customersParent
        );

        newCustomer.GetComponent<Customers>().speed = currentSpeed;
    }
}
