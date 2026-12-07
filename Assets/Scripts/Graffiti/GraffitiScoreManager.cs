using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GraffitiScoreManager : MonoBehaviour
{
    public TMP_Text scoreText;

    public int pointsPerPercentage = 10;
    public int stageBonus = 250;

    public int CurrentScore { get; private set; }

    private float accumulatedPercentage;

    void Start()
    {
        UpdateHUD();
    }

    public void AddTerritoryScore(float percentage)
    {
        accumulatedPercentage += Mathf.Max(0f, percentage);

        int points = Mathf.FloorToInt(
            accumulatedPercentage * pointsPerPercentage
        );

        accumulatedPercentage -=
            (float)points / pointsPerPercentage;

        CurrentScore += points;

        UpdateHUD();
    }

    public void AddStageBonus()
    {
        CurrentScore += stageBonus;

        UpdateHUD();
    }

    void UpdateHUD()
    {
        scoreText.text = CurrentScore.ToString();
    }
}
