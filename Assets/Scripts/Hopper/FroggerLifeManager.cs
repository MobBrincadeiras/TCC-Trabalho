using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FroggerLifeManager : MonoBehaviour
{
    public int maxLives = 3;

    public int CurrentLives { get; private set; }

    public Image[] hearts;

    public Sprite fullHeart;
    public Sprite emptyHeart;
    public FroggerManager froggerManager;

    void Start()
    {
        CurrentLives = maxLives;
        UpdateHearts();
    }

    public void LoseLife()
    {
        if (CurrentLives <= 0)
            return;

        CurrentLives--;

        UpdateHearts();

        if (CurrentLives <= 0)
        {
            froggerManager.EndGame();
        }
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].sprite = i < CurrentLives
                ? fullHeart
                : emptyHeart;
        }
    }
}
