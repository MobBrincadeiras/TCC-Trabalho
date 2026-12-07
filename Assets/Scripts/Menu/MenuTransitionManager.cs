using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuTransitionManager : MonoBehaviour
{
    [SerializeField] private RectTransform startButton;
    [SerializeField] private RectTransform configButton;
    [SerializeField] private RectTransform exitButton;

    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject playPanel;
    [SerializeField] private GameObject configPanel;
    [SerializeField] private GameObject mascot;
    [SerializeField] private GameObject playerHUD;
    [SerializeField] private GameObject customizationPanel;

    [SerializeField] private float duration = 0.4f;
    [SerializeField] private float buttonDelay = 0.06f;
    [SerializeField] private float buttonDistance = 500f;
    [SerializeField] private float panelDistance = 800f;
    [SerializeField] private float mascotDistance = 500f;
    [SerializeField] private float hiddenScale = 0.96f;
    [SerializeField] private float hudDistance = 250f;
    [SerializeField] private float customizationMascotDistance = 300f;

    private bool isTransitioning;

    private RectTransform[] buttons;
    private Vector2[] buttonPositions;

    private Vector2 playPosition;
    private Vector2 configPosition;
    private Vector2 mascotPosition;
    private Vector2 hudPosition;
    private Vector2 customizationPosition;

    private void Awake()
    {
        buttons = new RectTransform[]
        {
            startButton,
            configButton,
            exitButton
        };

        buttonPositions = new Vector2[buttons.Length];

        for (int i = 0; i < buttons.Length; i++)
        {
            buttonPositions[i] = buttons[i].anchoredPosition;
        }

        playPosition = playPanel
            .GetComponent<RectTransform>().anchoredPosition;

        configPosition = configPanel
            .GetComponent<RectTransform>().anchoredPosition;

        mascotPosition = mascot
            .GetComponent<RectTransform>().anchoredPosition;

        hudPosition = playerHUD
            .GetComponent<RectTransform>().anchoredPosition;
    }

    public void OpenPlay()
    {
        if (!isTransitioning)
            StartCoroutine(OpenPanel(playPanel, playPosition));
    }

    public void ClosePlay()
    {
        if (!isTransitioning)
            StartCoroutine(ClosePanel(playPanel, playPosition));
    }

    public void OpenConfig()
    {
        if (!isTransitioning)
            StartCoroutine(OpenPanel(configPanel, configPosition));
    }

    public void CloseConfig()
    {
        if (!isTransitioning)
            StartCoroutine(ClosePanel(configPanel, configPosition));
    }

    public void OpenCustomization()
    {
        if (!isTransitioning)
            StartCoroutine(OpenCustomizationRoutine());
    }

    public void CloseCustomization()
    {
        if (!isTransitioning)
            StartCoroutine(CloseCustomizationRoutine());
    }

    private IEnumerator OpenCustomizationRoutine()
    {
        isTransitioning = true;

        SetInteraction(mainMenu, false);
        SetInteraction(mascot, false);
        SetInteraction(playerHUD, false);

        StartCoroutine(MoveMascot(
            mascotPosition + Vector2.left * customizationMascotDistance
        ));

        StartCoroutine(AnimateElement(
            playerHUD.GetComponent<RectTransform>(),
            hudPosition,
            Vector2.up * hudDistance,
            false
        ));

        yield return StartCoroutine(AnimateButtons(false));

        mainMenu.SetActive(false);

        customizationPanel.SetActive(true);
        SetInteraction(customizationPanel, false);

        yield return StartCoroutine(AnimateElement(
            customizationPanel.GetComponent<RectTransform>(),
            customizationPosition,
            Vector2.right * panelDistance,
            true
        ));

        SetInteraction(customizationPanel, true);

        isTransitioning = false;
    }

    private IEnumerator CloseCustomizationRoutine()
    {
        isTransitioning = true;

        SetInteraction(customizationPanel, false);

        yield return StartCoroutine(AnimateElement(
            customizationPanel.GetComponent<RectTransform>(),
            customizationPosition,
            Vector2.right * panelDistance,
            false
        ));

        customizationPanel.SetActive(false);

        mainMenu.SetActive(true);
        SetInteraction(mainMenu, false);

        StartCoroutine(MoveMascot(mascotPosition));

        StartCoroutine(AnimateElement(
            playerHUD.GetComponent<RectTransform>(),
            hudPosition,
            Vector2.up * hudDistance,
            true
        ));

        yield return StartCoroutine(AnimateButtons(true));

        SetInteraction(mainMenu, true);
        SetInteraction(mascot, true);
        SetInteraction(playerHUD, true);

        isTransitioning = false;
    }

    private IEnumerator MoveMascot(Vector2 targetPosition)
    {
        RectTransform rect = mascot.GetComponent<RectTransform>();

        Vector2 startPosition = rect.anchoredPosition;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);
            float ease = Mathf.SmoothStep(0f, 1f, progress);

            rect.anchoredPosition = Vector2.Lerp(
                startPosition,
                targetPosition,
                ease
            );

            yield return null;
        }

        rect.anchoredPosition = targetPosition;
    }

    private IEnumerator OpenPanel(
        GameObject panel, Vector2 originalPosition)
    {
        isTransitioning = true;

        SetInteraction(mainMenu, false);
        SetInteraction(mascot, false);
        SetInteraction(playerHUD, false);

        StartCoroutine(AnimateElement(
            mascot.GetComponent<RectTransform>(),
            mascotPosition,
            Vector2.left * mascotDistance,
            false
        ));

        StartCoroutine(AnimateElement(
            playerHUD.GetComponent<RectTransform>(),
            hudPosition,
            Vector2.up * hudDistance,
            false
        ));

        yield return StartCoroutine(AnimateButtons(false));

        mainMenu.SetActive(false);
        mascot.SetActive(false);

        panel.SetActive(true);
        SetInteraction(panel, false);

        yield return StartCoroutine(AnimateElement(
            panel.GetComponent<RectTransform>(),
            originalPosition,
            Vector2.right * panelDistance,
            true
        ));

        SetInteraction(panel, true);

        isTransitioning = false;
    }

    private IEnumerator ClosePanel(
        GameObject panel, Vector2 originalPosition)
    {
        isTransitioning = true;

        SetInteraction(panel, false);

        yield return StartCoroutine(AnimateElement(
            panel.GetComponent<RectTransform>(),
            originalPosition,
            Vector2.right * panelDistance,
            false
        ));

        panel.SetActive(false);

        mainMenu.SetActive(true);
        mascot.SetActive(true);

        SetInteraction(mainMenu, false);
        SetInteraction(mascot, false);

        StartCoroutine(AnimateElement(
            mascot.GetComponent<RectTransform>(),
            mascotPosition,
            Vector2.left * mascotDistance,
            true
        ));

        StartCoroutine(AnimateElement(
            playerHUD.GetComponent<RectTransform>(),
            hudPosition,
            Vector2.up * hudDistance,
            true
        ));

        yield return StartCoroutine(AnimateButtons(true));

        SetInteraction(mainMenu, true);
        SetInteraction(mascot, true);
        SetInteraction(playerHUD, true);

        isTransitioning = false;
    }

    private IEnumerator AnimateButtons(bool opening)
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            StartCoroutine(AnimateElement(
                buttons[i],
                buttonPositions[i],
                Vector2.right * buttonDistance,
                opening
            ));

            if (i < buttons.Length - 1)
            {
                yield return new WaitForSecondsRealtime(
                    buttonDelay
                );
            }
        }

        yield return new WaitForSecondsRealtime(duration);
    }

    private IEnumerator AnimateElement(
        RectTransform rect,
        Vector2 originalPosition,
        Vector2 offset,
        bool opening)
    {
        CanvasGroup group = rect.GetComponent<CanvasGroup>();

        Vector3 originalScale = rect.localScale;

        Vector2 startPosition = opening
            ? originalPosition + offset
            : originalPosition;

        Vector2 endPosition = opening
            ? originalPosition
            : originalPosition + offset;

        float elapsed = 0f;

        rect.anchoredPosition = startPosition;
        group.alpha = opening ? 0f : 1f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / duration
            );

            float ease = opening
                ? 1f - Mathf.Pow(1f - progress, 3f)
                : Mathf.Pow(progress, 3f);

            rect.anchoredPosition = Vector2.Lerp(
                startPosition,
                endPosition,
                ease
            );

            group.alpha = opening
                ? ease
                : 1f - ease;

            float scale = opening
                ? Mathf.Lerp(hiddenScale, 1f, ease)
                : Mathf.Lerp(1f, hiddenScale, ease);

            rect.localScale = originalScale * scale;

            yield return null;
        }

        rect.anchoredPosition = endPosition;
        rect.localScale = originalScale;
        group.alpha = opening ? 1f : 0f;
    }

    private void SetInteraction(
        GameObject obj, bool value)
    {
        CanvasGroup group = obj.GetComponent<CanvasGroup>();

        group.interactable = value;
        group.blocksRaycasts = value;
    }
}
