using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private string menuScene = "Menu";

    [SerializeField] private float openDuration = 0.35f;
    [SerializeField] private float closeDuration = 0.25f;
    [SerializeField] private float initialScaleY = 0.01f;

    [SerializeField] private GameObject scoreObject;

    public static bool IsPaused { get; private set; }

    private RectTransform panelRect;
    private Vector3 originalScale;
    private bool isAnimating;

    private void Start()
    {
        IsPaused = false;
        isAnimating = false;

        panelRect = pausePanel.GetComponent<RectTransform>();
        originalScale = panelRect.localScale;

        pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (CountdownManager.IsCountingDown || isAnimating)
                return;

            if (IsPaused)
                ResumeGame();

            else if (Time.timeScale > 0f)
                PauseGame();
        }
    }

    public void PauseGame()
    {
        if (CountdownManager.IsCountingDown ||
            Time.timeScale == 0f || isAnimating)
            return;

        IsPaused = true;
        Time.timeScale = 0f;

        scoreObject.SetActive(false);

        StartCoroutine(AnimatePanel(true));
    }

    public void ResumeGame()
    {
        if (!IsPaused || isAnimating)
            return;

        StartCoroutine(AnimatePanel(false));
    }

    private IEnumerator AnimatePanel(bool opening)
    {
        isAnimating = true;

        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = true;

        float duration = Mathf.Max(
            0.01f,
            opening ? openDuration : closeDuration
        );

        float elapsed = 0f;

        if (opening)
        {
            panelRect.localScale = new Vector3(
                originalScale.x,
                originalScale.y * initialScaleY,
                originalScale.z
            );

            canvasGroup.alpha = 0f;
            pausePanel.SetActive(true);
        }

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / duration
            );

            float ease;

            if (opening)
                ease = 1f - Mathf.Pow(1f - progress, 3f);
            else
                ease = Mathf.Pow(progress, 3f);

            float scaleY = opening
                ? Mathf.Lerp(initialScaleY, 1f, ease)
                : Mathf.Lerp(1f, initialScaleY, ease);

            panelRect.localScale = new Vector3(
                originalScale.x,
                originalScale.y * scaleY,
                originalScale.z
            );

            canvasGroup.alpha = opening
                ? ease
                : 1f - ease;

            yield return null;
        }

        if (opening)
        {
            panelRect.localScale = originalScale;
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
        }
        else
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;

            pausePanel.SetActive(false);
            panelRect.localScale = originalScale;

            scoreObject.SetActive(true);

            IsPaused = false;
            Time.timeScale = 1f;
        }

        isAnimating = false;
    }

    public void RetryGame()
    {
        if (isAnimating)
            return;

        IsPaused = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void ReturnToMenu()
    {
        if (isAnimating)
            return;

        IsPaused = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene(menuScene);
    }
}