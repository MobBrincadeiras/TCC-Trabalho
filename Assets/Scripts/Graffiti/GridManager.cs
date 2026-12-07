using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int width = 60;
    public int height = 36;
    public float cellSize = 0.25f;

    public GameObject cellPrefab;
    public Transform cellsParent;
    public Transform[] drones;

    public Color emptyColor = new Color32(21, 16, 32, 255);
    public Color capturedColor = new Color32(255, 0, 128, 255);
    public Color trailColor = new Color32(0, 229, 255, 255);

    public enum CellState
    {
        Empty,
        Captured,
        Trail
    }

    private CellState[,] grid;
    private SpriteRenderer[,] cellRenderers;

    void Awake()
    {
        GenerateGrid();
    }

    void GenerateGrid()
    {
        grid = new CellState[width, height];
        cellRenderers = new SpriteRenderer[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GameObject cell = Instantiate(
                    cellPrefab,
                    GridToWorld(x, y),
                    Quaternion.identity,
                    cellsParent
                );

                cell.name = $"Cell_{x}_{y}";

                cellRenderers[x, y] =
                    cell.GetComponent<SpriteRenderer>();

                bool isBorder =
                    x == 0 || x == width - 1 ||
                    y == 0 || y == height - 1;

                SetCellState(
                    x, y,
                    isBorder ? CellState.Captured : CellState.Empty
                );
            }
        }
    }

    public Vector3 GridToWorld(int x, int y)
    {
        float offsetX = (width - 1) * cellSize / 2f;
        float offsetY = (height - 1) * cellSize / 2f;

        return new Vector3(
            x * cellSize - offsetX,
            y * cellSize - offsetY,
            0f
        );
    }

    public void SetCellState(int x, int y, CellState state)
    {
        grid[x, y] = state;

        bool isBorder =
            x == 0 || x == width - 1 ||
            y == 0 || y == height - 1;

        switch (state)
        {
            case CellState.Empty:
                cellRenderers[x, y].color = emptyColor;
                break;

            case CellState.Captured:
                cellRenderers[x, y].color =
                    isBorder ? capturedColor : Color.clear;
                break;

            case CellState.Trail:
                cellRenderers[x, y].color = trailColor;
                break;
        }
    }

    public CellState GetCellState(int x, int y)
    {
        return grid[x, y];
    }

    public bool IsInsideGrid(int x, int y)
    {
        return x >= 0 && x < width &&
               y >= 0 && y < height;
    }

    private List<Vector2Int> FloodFill(Vector2Int start, bool[,] visited)
    {
        List<Vector2Int> region = new List<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();

        Vector2Int[] directions =
        {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

        queue.Enqueue(start);
        visited[start.x, start.y] = true;

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();

            region.Add(current);

            foreach (Vector2Int direction in directions)
            {
                Vector2Int next = current + direction;

                if (!IsInsideGrid(next.x, next.y))
                    continue;

                if (visited[next.x, next.y])
                    continue;

                if (GetCellState(next.x, next.y)
                    != CellState.Empty)
                    continue;

                visited[next.x, next.y] = true;

                queue.Enqueue(next);
            }
        }

        return region;
    }

    public bool CaptureArea()
    {
        bool[,] visited = new bool[width, height];

        List<List<Vector2Int>> regions =
            new List<List<Vector2Int>>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (visited[x, y])
                    continue;

                if (GetCellState(x, y) != CellState.Empty)
                    continue;

                regions.Add(FloodFill(
                    new Vector2Int(x, y),
                    visited
                ));
            }
        }

        if (regions.Count < 2)
            return false;

        List<Vector2Int> smallestRegion = regions[0];

        foreach (List<Vector2Int> region in regions)
        {
            if (region.Count < smallestRegion.Count)
            {
                smallestRegion = region;
            }
        }

        foreach (Transform drone in drones)
        {
            if (drone == null)
                continue;

            Vector2Int droneCell = WorldToGrid(drone.position);

            if (!IsInsideGrid(droneCell.x, droneCell.y))
                return false;

            if (GetCellState(droneCell.x, droneCell.y)
                != CellState.Empty)
                return false;

            if (smallestRegion.Contains(droneCell))
                return false;
        }

        foreach (Vector2Int cell in smallestRegion)
        {
            SetCellState(
                cell.x,
                cell.y,
                CellState.Captured
            );
        }

        return true;
    }

    public float GetCapturedPercentage()
    {
        int capturedCells = 0;

        int totalCells = (width - 2) * (height - 2);

        for (int x = 1; x < width - 1; x++)
        {
            for (int y = 1; y < height - 1; y++)
            {
                if (GetCellState(x, y) == CellState.Captured)
                {
                    capturedCells++;
                }
            }
        }

        return (float)capturedCells / totalCells * 100f;
    }

    public Vector2Int WorldToGrid(Vector3 worldPosition)
    {
        float offsetX = (width - 1) * cellSize / 2f;
        float offsetY = (height - 1) * cellSize / 2f;

        int x = Mathf.RoundToInt(
            (worldPosition.x + offsetX) / cellSize
        );

        int y = Mathf.RoundToInt(
            (worldPosition.y + offsetY) / cellSize
        );

        return new Vector2Int(x, y);
    }

    public void ResetGrid()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                bool isBorder =
                    x == 0 || x == width - 1 ||
                    y == 0 || y == height - 1;

                SetCellState(
                    x, y,
                    isBorder ? CellState.Captured : CellState.Empty
                );
            }
        }
    }
}
