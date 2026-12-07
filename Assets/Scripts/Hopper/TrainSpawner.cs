using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrainSpawner : MonoBehaviour
{
    public GameObject trainPrefab;

    public float minWaitTime = 4f;
    public float maxWaitTime = 8f;

    public float warningDuration = 2f;
    public float blinkInterval = 0.2f;
    public Color warningColor = Color.red;

    public float trainSpeed = 14f;
    public float spawnX = 14f;

    private SpriteRenderer railwayRenderer;
    private Color originalColor;
    private int direction;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
        railwayRenderer = GetComponent<SpriteRenderer>();
        originalColor = railwayRenderer.color;

        direction = Random.Range(0, 2) == 0 ? -1 : 1;

        StartCoroutine(TrainCycle());
    }

    IEnumerator TrainCycle()
    {
        while (true)
        {
            yield return new WaitUntil(IsRailwayVisible);

            yield return new WaitForSeconds(
                Random.Range(minWaitTime, maxWaitTime)
            );

            yield return new WaitUntil(IsRailwayVisible);

            yield return StartCoroutine(Warning());

            GameObject train = SpawnTrain();

            yield return new WaitUntil(() => train == null);
        }
    }

    IEnumerator Warning()
    {
        float elapsedTime = 0f;
        bool warningActive = false;

        while (elapsedTime < warningDuration)
        {
            warningActive = !warningActive;

            railwayRenderer.color = warningActive
                ? warningColor
                : originalColor;

            yield return new WaitForSeconds(blinkInterval);

            elapsedTime += blinkInterval;
        }

        railwayRenderer.color = originalColor;
    }

    GameObject SpawnTrain()
    {
        Vector3 spawnPosition = new Vector3(
            -spawnX * direction,
            transform.position.y,
            0f
        );

        GameObject train = Instantiate(
            trainPrefab,
            spawnPosition,
            Quaternion.identity
        );

        train.transform.SetParent(transform, true);

        FroggerVehicle vehicle =
            train.GetComponent<FroggerVehicle>();

        vehicle.speed = trainSpeed;
        vehicle.direction = direction;

        return train;
    }

    bool IsRailwayVisible()
    {
        float cameraY = mainCamera.transform.position.y;
        float cameraSize = mainCamera.orthographicSize;

        float bottomY = cameraY - cameraSize;
        float topY = cameraY + cameraSize;

        return transform.position.y >= bottomY &&
               transform.position.y <= topY;
    }
}
