using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FroggerPlayerController : MonoBehaviour
{
    public float moveDistance = 1f;
    public float moveDuration = 0.12f;

    public float minX = -8f;
    public float maxX = 8f;
    public FroggerMapManager mapManager;
    public FroggerScoreManager scoreManager;

    private bool isMoving = false;
    private bool isStunned = false;

    void Update()
    {
        if (isMoving || isStunned || Time.timeScale == 0f)
            return;

        Vector3 direction = Vector3.zero;

        if (Input.GetKeyDown(KeyCode.W))
            direction = Vector3.up;

        else if (Input.GetKeyDown(KeyCode.S))
            direction = Vector3.down;

        else if (Input.GetKeyDown(KeyCode.A))
            direction = Vector3.left;

        else if (Input.GetKeyDown(KeyCode.D))
            direction = Vector3.right;

        if (direction != Vector3.zero)
        {
            Vector3 targetPosition =
                transform.position + direction * moveDistance;

            if (targetPosition.x < minX ||
                targetPosition.x > maxX ||
                targetPosition.y < mapManager.MinWalkableY)
                return;

            StartCoroutine(Move(targetPosition));
        }
    }

    IEnumerator Move(Vector3 targetPosition)
    {
        isMoving = true;

        Vector3 startPosition = transform.position;

        float elapsedTime = 0f;

        while (elapsedTime < moveDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsedTime / moveDuration
            );

            transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                t
            );

            yield return null;
        }

        transform.position = targetPosition;

        scoreManager.CheckProgress(transform.position.y);

        isMoving = false;
    }

    public void Respawn(Vector3 position)
    {
        StopAllCoroutines();

        isMoving = false;
        isStunned = true;

        transform.position = position;
    }

    public void EndStun()
    {
        isStunned = false;
    }
}
