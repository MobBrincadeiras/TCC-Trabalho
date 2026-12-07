using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TapperLifeManager : MonoBehaviour
{

    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;

    public int maxLives = 3;

    public int CurrentLives { get; private set; }

    public bool IsGameOver => CurrentLives <= 0;

    void Awake()
    {
        CurrentLives = maxLives;
    }

    void Start()
    {
        UpdateLivesUI();
    }

    public void LoseLife()
    {
        if (IsGameOver)
            return;

        CurrentLives--;
        UpdateLivesUI();
    }

    void UpdateLivesUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].sprite = i < CurrentLives
                ? fullHeart
                : emptyHeart;

            hearts[i].enabled = i < maxLives;
        }
    }
}
