using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VehicleSpawner : MonoBehaviour
{
    public GameObject vehiclePrefab;

    public float minSpeed = 2.5f;
    public float maxSpeed = 4f;

    public float minSpawnInterval = 1.5f;
    public float maxSpawnInterval = 3f;

    public float spawnX = 11f;

    private int direction;
    private float laneSpeed;

    private FroggerDifficultyManager difficultyManager;

    void Start()
    {
        difficultyManager = FindObjectOfType<FroggerDifficultyManager>();

        direction = Random.Range(0, 2) == 0 ? -1 : 1;

        laneSpeed = Random.Range(minSpeed, maxSpeed)
            * difficultyManager.SpeedMultiplier;

        StartCoroutine(SpawnVehicles());
    }

    IEnumerator SpawnVehicles()
    {
        yield return new WaitForSeconds(
            Random.Range(0f, maxSpawnInterval)
        );

        while (true)
        {
            SpawnVehicle();

            yield return new WaitForSeconds(
                Random.Range(
                    minSpawnInterval,
                    maxSpawnInterval
                ) * difficultyManager.IntervalMultiplier
            );
        }
    }

    void SpawnVehicle()
    {
        Vector3 spawnPosition = new Vector3(
            -spawnX * direction,
            transform.position.y,
            0f
        );

        GameObject vehicle = Instantiate(
            vehiclePrefab,
            spawnPosition,
            Quaternion.identity
        );

        vehicle.transform.SetParent(transform, true);

        FroggerVehicle vehicleScript =
            vehicle.GetComponent<FroggerVehicle>();

        vehicleScript.direction = direction;
        vehicleScript.speed = laneSpeed;
    }
}
