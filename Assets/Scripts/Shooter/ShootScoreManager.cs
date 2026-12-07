using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ShootScoreManager : MonoBehaviour
{
    public TMP_Text scoreText;

    public int CurrentScore => score;

    private int score = 0;

    void Start()
    {
        UpdateScore();
    }

    public void AddPoints(int points)
    {
        score += points;
        UpdateScore();
    }

    void UpdateScore()
    {
        scoreText.text = score.ToString();
    }
}
