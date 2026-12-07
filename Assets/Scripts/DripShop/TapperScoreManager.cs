using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TapperScoreManager : MonoBehaviour
{
    public TMP_Text scoreText;

    public int CurrentScore { get; private set; }

    void Start()
    {
        UpdateScoreText();
    }

    public void AddPoints(int points)
    {
        CurrentScore += points;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        scoreText.text = CurrentScore.ToString();
    }
}
