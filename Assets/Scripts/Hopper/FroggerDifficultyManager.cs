using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FroggerDifficultyManager : MonoBehaviour
{
    public Transform player;

    public float maxDifficultyDistance = 100f;

    public float maxSpeedMultiplier = 1.8f;
    public float minIntervalMultiplier = 0.6f;

    private float highestDistance = 0f;

    public float Difficulty =>
        Mathf.Clamp01(highestDistance / maxDifficultyDistance);

    public float SpeedMultiplier =>
        Mathf.Lerp(1f, maxSpeedMultiplier, Difficulty);

    public float IntervalMultiplier =>
        Mathf.Lerp(1f, minIntervalMultiplier, Difficulty);

    void Update()
    {
        highestDistance = Mathf.Max(
            highestDistance,
            player.position.y
        );
    }
}
