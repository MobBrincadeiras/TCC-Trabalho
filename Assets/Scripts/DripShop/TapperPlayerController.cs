using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TapperPlayerController : MonoBehaviour
{
    public Transform[] playerPositions;
    public Transform boxContainer;

    public GameObject clothingBoxPrefab;
    public Transform throwPoint;

    public float throwCooldown = 0.4f;

    private float nextThrowTime;

    private int currentLane = 0;

    public int CurrentLane => currentLane;

    void Start()
    {
        UpdatePosition();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (Input.GetKeyDown(KeyCode.W) && currentLane > 0)
        {
            currentLane--;
            UpdatePosition();
        }

        if (Input.GetKeyDown(KeyCode.S) &&
            currentLane < playerPositions.Length - 1)
        {
            currentLane++;
            UpdatePosition();
        }

        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= nextThrowTime)
        {
            ThrowBox();
        }
    }

    void UpdatePosition()
    {
        transform.position = playerPositions[currentLane].position;
    }

    void ThrowBox()
    {
        Instantiate(
            clothingBoxPrefab,
            throwPoint.position,
            Quaternion.identity,
            boxContainer
        );

        nextThrowTime = Time.time + throwCooldown;
    }
}
