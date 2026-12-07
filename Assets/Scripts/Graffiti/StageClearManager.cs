using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StageClearManager : MonoBehaviour
{
    [SerializeField] private GameObject stageClearPanel;
    [SerializeField] private Image flashImage;
    [SerializeField] private TMP_Text stageClearText;
    [SerializeField] private TMP_Text stageBonusText;
    [SerializeField] private CanvasGroup bonusCanvasGroup;

    [SerializeField] private float duration = 1.5f;
    [SerializeField] private float bonusDelay = 0.3f;

    [SerializeField] private Color firstColor = Color.magenta;
    [SerializeField] private Color secondColor = Color.cyan;

    [Range(0f, 1f)]
    [SerializeField] private float flashIntensity = 0.2f;

    [SerializeField] private float flashSpeed = 2f;

    private void Start()
    {
        stageClearPanel.SetActive(false);
    }

    public IEnumerator PlayStageClear(int bonus)
    {
        Time.timeScale = 0f;

        stageClearPanel.SetActive(true);

        stageClearText.text = "FASE CONCLUIDA!";
        stageBonusText.text = "+" + bonus + " PONTOS";

        stageClearText.rectTransform.localScale =
            Vector3.one * 1.4f;

        stageBonusText.rectTransform.localScale =
            Vector3.one * 0.7f;

        bonusCanvasGroup.alpha = 0f;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float cycle = elapsed * flashSpeed;

            int colorIndex = Mathf.FloorToInt(cycle) % 2;

            float pulse = cycle % 1f;

            Color flashColor = colorIndex == 0
                ? firstColor
                : secondColor;

            flashColor.a = Mathf.Sin(pulse * Mathf.PI)
                * flashIntensity;

            flashImage.color = flashColor;

            float textProgress = Mathf.Clamp01(
                elapsed / 0.35f
            );

            float textScale = Mathf.Lerp(
                1.4f,
                1f,
                Mathf.SmoothStep(0f, 1f, textProgress)
            );

            stageClearText.rectTransform.localScale =
                Vector3.one * textScale;

            if (elapsed >= bonusDelay)
            {
                float bonusProgress = Mathf.Clamp01(
                    (elapsed - bonusDelay) / 0.3f
                );

                bonusCanvasGroup.alpha = bonusProgress;

                float bonusScale = Mathf.Lerp(
                    0.7f,
                    1f,
                    Mathf.SmoothStep(0f, 1f, bonusProgress)
                );

                stageBonusText.rectTransform.localScale =
                    Vector3.one * bonusScale;
            }

            yield return null;
        }

        Color finalColor = flashImage.color;
        finalColor.a = 0f;
        flashImage.color = finalColor;

        stageClearPanel.SetActive(false);
    }
}