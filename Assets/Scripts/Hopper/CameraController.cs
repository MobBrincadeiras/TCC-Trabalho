using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;

    [Header("Movimentacao")]
    public float offsetY = 2f;
    public float smoothSpeed = 5f;

    void Start()
    {
        transform.position = new Vector3(
            transform.position.x,
            player.position.y + offsetY,
            transform.position.z
        );
    }

    void LateUpdate()
    {
        if (Time.timeScale == 0f)
            return;

        float targetY = player.position.y + offsetY;

        Vector3 targetPosition = new Vector3(
            transform.position.x,
            targetY,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            1f - Mathf.Exp(-smoothSpeed * Time.deltaTime)
        );
    }
}
