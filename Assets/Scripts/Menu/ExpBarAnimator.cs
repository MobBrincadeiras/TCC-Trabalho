using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ExpBarAnimator : MonoBehaviour
{
    public Slider expSlider;
    public TMP_Text expText;
    public TMP_Text levelText;

    public float animationDuration = 1.2f;
    public float startDelay = 0.5f;
    public float levelUpDelay = 0.3f;

    void Start()
    {
        if (PlayerData.HasPendingExpAnimation)
        {
            StartCoroutine(AnimateExperience());
        }
        else
        {
            UpdateDisplay(
                PlayerData.Level,
                PlayerData.Experience
            );
        }
    }

    int GetRequiredExp(int level)
    {
        return 100 + (level - 1) * 50;
    }

    void UpdateDisplay(int level, float exp)
    {
        int requiredExp = GetRequiredExp(level);

        expSlider.value = exp / requiredExp;

        expText.text = Mathf.FloorToInt(exp)
            + " / " + requiredExp;

        levelText.text = "LVL: " + level.ToString();
    }

    IEnumerator AnimateExperience()
    {
        int currentLevel = PlayerData.PreviousLevel;
        float currentExp = PlayerData.PreviousExperience;

        int targetLevel = PlayerData.Level;
        int targetExp = PlayerData.Experience;

        UpdateDisplay(currentLevel, currentExp);

        yield return new WaitForSecondsRealtime(startDelay);

        while (currentLevel < targetLevel)
        {
            int requiredExp = GetRequiredExp(currentLevel);

            yield return StartCoroutine(
                AnimateFill(
                    currentLevel,
                    currentExp,
                    requiredExp
                )
            );

            yield return new WaitForSecondsRealtime(levelUpDelay);

            currentLevel++;
            currentExp = 0;

            UpdateDisplay(currentLevel, currentExp);
        }

        yield return StartCoroutine(
            AnimateFill(
                currentLevel,
                currentExp,
                targetExp
            )
        );

        UpdateDisplay(targetLevel, targetExp);

        PlayerData.FinishExpAnimation();
    }

    IEnumerator AnimateFill(int level, float from, float to)
    {
        if (Mathf.Approximately(from, to))
            yield break;

        float elapsedTime = 0f;

        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsedTime / animationDuration
            );

            float exp = Mathf.Lerp(from, to, progress);

            UpdateDisplay(level, exp);

            yield return null;
        }

        UpdateDisplay(level, to);
    }
}
