using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CountdownManager : MonoBehaviour
{
    [SerializeField] private GameObject countdownPanel;
    [SerializeField] private TMP_Text countdownText;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private GameObject scoreObject;

    [SerializeField] private float startScale = 1.5f;
    [SerializeField] private float endScale = 0.8f;

    public static bool IsCountingDown { get; private set; }

    private void Start()
    {
        IsCountingDown = false;
        StartCountdown();
    }

    public void StartCountdown()
    {
        if (IsCountingDown)
            return;

        StartCoroutine(CountdownRoutine());
    }

    private IEnumerator CountdownRoutine()
    {
        IsCountingDown = true;

        Time.timeScale = 0f;

        countdownPanel.SetActive(true);
        scoreObject.SetActive(false);

        for (int i = 3; i > 0; i--)
        {
            yield return StartCoroutine(
                AnimateText(i.ToString(), 1f)
            );
        }

        yield return StartCoroutine(
            AnimateText("GO!", 0.4f)
        );

        countdownPanel.SetActive(false);
        scoreObject.SetActive(true);

        IsCountingDown = false;

        Time.timeScale = 1f;
    }

    private IEnumerator AnimateText(
        string text, float duration)
    {
        countdownText.text = text;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            float progress = elapsed / duration;

            float scale = Mathf.Lerp(
                startScale,
                endScale,
                Mathf.SmoothStep(0f, 1f, progress)
            );

            countdownText.rectTransform.localScale =
                Vector3.one * scale;

            canvasGroup.alpha =
                1f - Mathf.Pow(progress, 4f);

            elapsed += Time.unscaledDeltaTime;

            yield return null;
        }

        canvasGroup.alpha = 0f;
    }
}
