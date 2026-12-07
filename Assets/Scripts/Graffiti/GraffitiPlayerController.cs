using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GraffitiPlayerController : MonoBehaviour
{
    public GridManager gridManager;
    public GraffitiLifeManager lifeManager;
    public GraffitiProgressManager progressManager;
    public GraffitiManager graffitiManager;
    public GraffitiScoreManager scoreManager;

    public float moveInterval = 0.05f;
    public float stunDuration = 1.5f;
    public float blinkInterval = 0.15f;

    private Vector2Int gridPosition;
    private float moveTimer;
    private bool isDrawing = false;
    private Vector2Int lastSafePosition;
    private bool isStunned = false;
    private SpriteRenderer playerRenderer;

    private List<Vector2Int> trail = new List<Vector2Int>();

    void Start()
    {
        gridPosition = new Vector2Int(
            gridManager.width / 2,
            0
        );

        playerRenderer = GetComponent<SpriteRenderer>();
        lastSafePosition = gridPosition;
        UpdatePosition();
    }

    void Update()
    {
        if (isStunned || Time.timeScale == 0f)
            return;

        moveTimer += Time.deltaTime;

        if (moveTimer < moveInterval)
            return;

        Vector2Int direction = Vector2Int.zero;

        if (Input.GetKey(KeyCode.W))
            direction = Vector2Int.up;
        else if (Input.GetKey(KeyCode.S))
            direction = Vector2Int.down;
        else if (Input.GetKey(KeyCode.A))
            direction = Vector2Int.left;
        else if (Input.GetKey(KeyCode.D))
            direction = Vector2Int.right;

        if (direction != Vector2Int.zero)
        {
            Move(direction);
            moveTimer = 0f;
        }
    }

    void Move(Vector2Int direction)
    {
        Vector2Int nextPosition = gridPosition + direction;

        if (!gridManager.IsInsideGrid(
            nextPosition.x, nextPosition.y))
            return;

        GridManager.CellState nextState =
            gridManager.GetCellState(
                nextPosition.x,
                nextPosition.y
            );

        if (nextState == GridManager.CellState.Trail)
            return;

        if (nextState == GridManager.CellState.Empty)
        {
            if (!isDrawing)
                lastSafePosition = gridPosition;

            isDrawing = true;

            gridPosition = nextPosition;

            gridManager.SetCellState(
                gridPosition.x,
                gridPosition.y,
                GridManager.CellState.Trail
            );

            trail.Add(gridPosition);

            foreach (Transform drone in gridManager.drones)
            {
                if (drone == null)
                    continue;

                Vector2Int droneCell =
                    gridManager.WorldToGrid(drone.position);

                if (trail.Contains(droneCell))
                {
                    CancelTrail();
                    return;
                }
            }
        }
        else
        {
            gridPosition = nextPosition;

            if (isDrawing)
                CloseTrail();

            lastSafePosition = gridPosition;
        }

        UpdatePosition();
    }

    void CloseTrail()
    {
        float previousPercentage =
            gridManager.GetCapturedPercentage();

        bool captured = gridManager.CaptureArea();

        foreach (Vector2Int cell in trail)
        {
            gridManager.SetCellState(
                cell.x,
                cell.y,
                captured
                    ? GridManager.CellState.Captured
                    : GridManager.CellState.Empty
            );
        }

        trail.Clear();
        isDrawing = false;

        float currentPercentage =
            gridManager.GetCapturedPercentage();

        scoreManager.AddTerritoryScore(
            currentPercentage - previousPercentage
        );

        progressManager.UpdateProgress();

        graffitiManager.CheckStageCompletion();
    }

    void UpdatePosition()
    {
        transform.position = gridManager.GridToWorld(
            gridPosition.x,
            gridPosition.y
        );
    }

    public bool IsDrawing()
    {
        return isDrawing;
    }

    public void CancelTrail()
    {
        if (!isDrawing || isStunned)
            return;

        foreach (Vector2Int cell in trail)
        {
            gridManager.SetCellState(
                cell.x,
                cell.y,
                GridManager.CellState.Empty
            );
        }

        trail.Clear();

        isDrawing = false;

        gridPosition = lastSafePosition;

        UpdatePosition();

        lifeManager.LoseLife();

        if (lifeManager.CurrentLives > 0)
        {
            StartCoroutine(StunRoutine());
        }
    }

    public void ResetPlayer()
    {
        trail.Clear();
        isDrawing = false;
        moveTimer = 0f;

        gridPosition = new Vector2Int(
            gridManager.width / 2,
            0
        );

        lastSafePosition = gridPosition;

        UpdatePosition();
    }

    IEnumerator StunRoutine()
    {
        isStunned = true;

        float elapsedTime = 0f;

        while (elapsedTime < stunDuration)
        {
            playerRenderer.enabled = !playerRenderer.enabled;

            yield return new WaitForSeconds(blinkInterval);

            elapsedTime += blinkInterval;
        }

        playerRenderer.enabled = true;

        moveTimer = 0f;
        isStunned = false;
    }
}
