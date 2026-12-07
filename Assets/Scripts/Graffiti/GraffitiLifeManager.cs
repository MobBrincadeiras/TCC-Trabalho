using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GraffitiLifeManager : MonoBehaviour
{
    public GraffitiManager graffitiManager;
    public int maxLives = 3;

    public Image[] hearts;

    public Sprite fullHeart;
    public Sprite emptyHeart;

    public int CurrentLives { get; private set; }

    void Awake()
    {
        CurrentLives = maxLives;
        UpdateHUD();
    }

    public void LoseLife()
    {
        if (CurrentLives <= 0)
            return;

        CurrentLives--;

        UpdateHUD();

        if (CurrentLives <= 0)
        {
            graffitiManager.EndGame();
        }
    }

    void UpdateHUD()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < CurrentLives)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
        }
    }
}
