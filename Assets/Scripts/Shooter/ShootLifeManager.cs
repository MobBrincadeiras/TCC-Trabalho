using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShootLifeManager : MonoBehaviour
{
    public int maxLives = 3;
    private int currentLives;

    [Header("Interface de Vida")]
    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;

    public bool IsGameOver { get; private set; }

    void Start()
    {
        currentLives = maxLives;
        UpdateLivesUI();
    }

    public void LoseLife()
    {
        if (IsGameOver)
            return;

        currentLives--;

        UpdateLivesUI();

        if (currentLives <= 0)
        {
            IsGameOver = true;
        }
    }

    void UpdateLivesUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].sprite = i < currentLives
                ? fullHeart
                : emptyHeart;

            hearts[i].enabled = i < maxLives;
        }
    }
}
