using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Drones : MonoBehaviour
{
    public GridManager gridManager;
    public GraffitiPlayerController player;

    public float speed = 3f;

    private Vector2 direction;

    void Start()
    {
        direction = new Vector2(
            Random.value > 0.5f ? 1f : -1f,
            Random.value > 0.5f ? 1f : -1f
        ).normalized;
    }

    void Update()
    {
        Vector3 movement =
            direction * speed * Time.deltaTime;

        Vector3 nextX = transform.position +
            new Vector3(movement.x, 0f, 0f);

        if (CanMove(nextX))
        {
            transform.position = nextX;
        }
        else
        {
            direction.x *= -1f;
        }

        Vector3 nextY = transform.position +
            new Vector3(0f, movement.y, 0f);

        if (CanMove(nextY))
        {
            transform.position = nextY;
        }
        else
        {
            direction.y *= -1f;
        }

        CheckTrailCollision();
    }

    bool CanMove(Vector3 position)
    {
        Vector2Int cell = gridManager.WorldToGrid(position);

        if (!gridManager.IsInsideGrid(cell.x, cell.y))
            return false;

        return gridManager.GetCellState(cell.x, cell.y)
            != GridManager.CellState.Captured;
    }

    void CheckTrailCollision()
    {
        Vector2Int cell =
            gridManager.WorldToGrid(transform.position);

        if (!gridManager.IsInsideGrid(cell.x, cell.y))
            return;

        if (gridManager.GetCellState(cell.x, cell.y)
            == GridManager.CellState.Trail)
        {
            player.CancelTrail();
        }
    }

    public void ResetDrone()
    {
        transform.position = Vector3.zero;

        direction = new Vector2(
            Random.value > 0.5f ? 1f : -1f,
            Random.value > 0.5f ? 1f : -1f
        ).normalized;
    }
}
