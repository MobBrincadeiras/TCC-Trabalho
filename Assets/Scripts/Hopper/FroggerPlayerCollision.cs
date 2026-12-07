using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FroggerPlayerCollision : MonoBehaviour
{
    public FroggerLifeManager lifeManager;
    public FroggerPlayerController playerController;
    public Camera mainCamera;
    public FroggerScoreManager scoreManager;

    public float stunDuration = 1.5f;
    public float blinkInterval = 0.15f;

    private bool isInvulnerable = false;

    private Vector3 lastSafePosition;
    private SpriteRenderer playerRenderer;

    void Start()
    {
        lastSafePosition = transform.position;
        playerRenderer = GetComponent<SpriteRenderer>();
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("SafeZone"))
        {
            lastSafePosition = new Vector3(
                Mathf.Round(transform.position.x),
                other.transform.position.y,
                transform.position.z
            );
        }

        if (isInvulnerable || lifeManager.CurrentLives <= 0)
            return;

        if (other.GetComponent<FroggerVehicle>() != null)
        {
            TakeDamage();
        }
    }

    void TakeDamage()
    {
        isInvulnerable = true;

        lifeManager.LoseLife();

        if (lifeManager.CurrentLives <= 0)
            return;

        Vector3 respawnPosition = FindSafePosition();

        playerController.Respawn(respawnPosition);

        scoreManager.LoseProgress(respawnPosition.y);

        StartCoroutine(Stun());
    }

    Vector3 FindSafePosition()
    {
        return lastSafePosition;
    }

    IEnumerator Stun()
    {
        float elapsedTime = 0f;

        while (elapsedTime < stunDuration)
        {
            playerRenderer.enabled =
                !playerRenderer.enabled;

            yield return new WaitForSeconds(blinkInterval);

            elapsedTime += blinkInterval;
        }

        playerRenderer.enabled = true;

        playerController.EndStun();

        isInvulnerable = false;
    }
}
