using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    public GameObject[] targetPrefabs;
    public Transform targetsParent;

    public Transform[] spawnPoints;

    private GameObject[] occupiedPoints;

    public float initialSpawnInterval = 1.5f;
    public float minSpawnInterval = 0.3f;

    public float initialLifetime = 4f;
    public float minLifetime = 1f;

    public float pointsPerDifficulty = 100f;
    public float spawnReduction = 0.25f;
    public float lifetimeReduction = 0.5f;

    public float[] spawnWeights;
    public float[] finalSpawnWeights;
    public float maxDifficultyScore = 800f;

    private ShootScoreManager scoreManager;
    private ShootLifeManager lifeManager;

    private float spawnTimer;

    void Start()
    {
        scoreManager = GetComponent<ShootScoreManager>();
        lifeManager = GetComponent<ShootLifeManager>();

        occupiedPoints = new GameObject[spawnPoints.Length];
        SpawnTarget();
    }

    void Update()
    {
        if (lifeManager.IsGameOver)
            return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= GetSpawnInterval())
        {
            SpawnTarget();
            spawnTimer = 0f;
        }
    }

    float GetDifficulty()
    {
        return scoreManager.CurrentScore / pointsPerDifficulty;
    }

    float GetSpawnInterval()
    {
        return Mathf.Max(
            minSpawnInterval,
            initialSpawnInterval - GetDifficulty() * spawnReduction
        );
    }

    float GetLifetime()
    {
        return Mathf.Max(
            minLifetime,
            initialLifetime - GetDifficulty() * lifetimeReduction
        );
    }

    public void SpawnTarget()
    {
        if (lifeManager.IsGameOver)
            return;

        if (targetPrefabs.Length == 0)
            return;

        List<int> freePoints = new List<int>();

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (occupiedPoints[i] == null)
            {
                freePoints.Add(i);
            }
        }

        if (freePoints.Count == 0)
            return;

        int randomPoint = freePoints[
            Random.Range(0, freePoints.Count)
        ];

        int randomIndex = GetRandomTargetIndex();

        GameObject newTarget = Instantiate(
            targetPrefabs[randomIndex],
            spawnPoints[randomPoint].position,
            Quaternion.identity,
            targetsParent
        );

        occupiedPoints[randomPoint] = newTarget;

        Target target = newTarget.GetComponent<Target>();

        if (target != null)
        {
            target.Setup(
                scoreManager,
                this,
                lifeManager,
                GetLifetime()
            );
        }
    }

    int GetRandomTargetIndex()
    {
        float difficulty = Mathf.Clamp01(
            scoreManager.CurrentScore /
            Mathf.Max(1f, maxDifficultyScore)
        );

        float[] currentWeights = new float[spawnWeights.Length];

        float totalWeight = 0f;

        for (int i = 0; i < spawnWeights.Length; i++)
        {
            currentWeights[i] = Mathf.Lerp(
                spawnWeights[i],
                finalSpawnWeights[i],
                difficulty
            );

            totalWeight += currentWeights[i];
        }

        float randomValue = Random.Range(0f, totalWeight);

        for (int i = 0; i < currentWeights.Length; i++)
        {
            if (randomValue < currentWeights[i])
            {
                return i;
            }

            randomValue -= currentWeights[i];
        }

        return currentWeights.Length - 1;
    }
}
