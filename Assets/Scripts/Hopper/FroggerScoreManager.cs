using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FroggerScoreManager : MonoBehaviour
{
    public int pointsPerRow = 10;

    public int CurrentScore { get; private set; }

    private int highestRow = 0;

    public TMP_Text scoreText;

    void Start()
    {
        CurrentScore = 0;
        highestRow = 0;

        UpdateScoreText();
    }

    public void CheckProgress(float playerY)
    {
        int currentRow = Mathf.RoundToInt(playerY);

        if (currentRow <= highestRow)
            return;

        int newRows = currentRow - highestRow;

        CurrentScore += newRows * pointsPerRow;

        highestRow = currentRow;

        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        scoreText.text = CurrentScore.ToString();
    }

    public void LoseProgress(float respawnY)
    {
        int respawnRow = Mathf.RoundToInt(respawnY);

        highestRow = Mathf.Max(0, respawnRow);

        CurrentScore = highestRow * pointsPerRow;

        UpdateScoreText();
    }
}
