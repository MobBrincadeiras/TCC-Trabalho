using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    public enum TargetType
    {
        Normal,
        Dangerous,
        Bonus,
        Resistant
    }

    public TargetType targetType;

    public int points = 10;
    public int hitsRequired = 1;

    private int currentHits;

    private ShootScoreManager scoreManager;
    private TargetSpawner spawner;
    private ShootLifeManager lifeManager;

    public void Setup(ShootScoreManager manager, TargetSpawner targetSpawner, ShootLifeManager lives, float lifetime)
    {
        scoreManager = manager;
        spawner = targetSpawner;
        lifeManager = lives;

        GetComponent<TargetAnimation>().PlayAnimation(lifetime);
    }

    public void Hit()
    {
        currentHits++;

        if (currentHits < hitsRequired)
        {
            GetComponent<TargetAnimation>().PlayDamageAnimation();
            return;
        }

        switch (targetType)
        {
            case TargetType.Normal:
            case TargetType.Bonus:
            case TargetType.Resistant:
                scoreManager.AddPoints(points);
                break;

            case TargetType.Dangerous:
                lifeManager.LoseLife();
                break;
        }

        GetComponent<TargetAnimation>().PlayDeathAnimation();
    }
}