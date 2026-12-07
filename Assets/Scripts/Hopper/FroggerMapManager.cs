using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FroggerMapManager : MonoBehaviour
{
    public Transform player;
    public Camera mainCamera;
    public Transform terrainContainer;

    public GameObject sidewalkPrefab;
    public GameObject roadPrefab;
    public GameObject avenuePrefab;
    public GameObject railwayPrefab;

    public int initialSafeRows = 3;
    public int rowsAhead = 12;
    public int rowsBehind = 3;

    public int minSidewalkRows = 1;
    public int maxSidewalkRows = 2;

    public int minRoadRows = 2;
    public int maxRoadRows = 4;

    public int minAvenueRows = 2;
    public int maxAvenueRows = 3;

    private int nextRowY;
    private bool nextSegmentIsSafe = false;

    private Queue<GameObject> activeRows =
        new Queue<GameObject>();

    public float MinWalkableY
    {
        get
        {
            if (activeRows.Count == 0)
                return 0f;

            return Mathf.Max(
                0f,
                activeRows.Peek().transform.position.y + 3f
            );
        }
    }

    void Start()
    {
        nextRowY = Mathf.FloorToInt(
            mainCamera.transform.position.y -
            mainCamera.orthographicSize
        ) - 1;

        while (nextRowY < initialSafeRows)
        {
            SpawnRow(sidewalkPrefab);
        }

        GenerateRows();
    }

    void Update()
    {
        GenerateRows();
        RemoveOldRows();
    }

    void GenerateRows()
    {
        int targetY = Mathf.CeilToInt(
            Mathf.Max(
                player.position.y,
                mainCamera.transform.position.y
            )
        ) + rowsAhead;

        while (nextRowY <= targetY)
        {
            GenerateSegment();
        }
    }

    void GenerateSegment()
    {
        GameObject selectedPrefab;
        int segmentLength;

        if (nextSegmentIsSafe)
        {
            selectedPrefab = sidewalkPrefab;

            segmentLength = Random.Range(
                minSidewalkRows,
                maxSidewalkRows + 1
            );
        }
        else
        {
            int random = Random.Range(0, 100);

            if (random < 60)
            {
                selectedPrefab = roadPrefab;

                segmentLength = Random.Range(
                    minRoadRows,
                    maxRoadRows + 1
                );
            }
            else if (random < 90)
            {
                selectedPrefab = avenuePrefab;

                segmentLength = Random.Range(
                    minAvenueRows,
                    maxAvenueRows + 1
                );
            }
            else
            {
                selectedPrefab = railwayPrefab;
                segmentLength = 1;
            }
        }

        for (int i = 0; i < segmentLength; i++)
        {
            SpawnRow(selectedPrefab);
        }

        nextSegmentIsSafe = !nextSegmentIsSafe;
    }

    void SpawnRow(GameObject prefab)
    {
        Vector3 position = new Vector3(
            0f,
            nextRowY,
            0f
        );

        GameObject row = Instantiate(
            prefab,
            position,
            Quaternion.identity,
            terrainContainer
        );

        activeRows.Enqueue(row);

        nextRowY++;
    }

    void RemoveOldRows()
    {
        float removalY =
            mainCamera.transform.position.y -
            mainCamera.orthographicSize -
            rowsBehind;

        while (activeRows.Count > 0)
        {
            GameObject oldestRow = activeRows.Peek();

            if (oldestRow.transform.position.y >= removalY)
                break;

            activeRows.Dequeue();
            Destroy(oldestRow);
        }
    }
}
