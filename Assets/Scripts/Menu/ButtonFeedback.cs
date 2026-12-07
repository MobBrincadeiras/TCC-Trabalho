using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonFeedback : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    [Header("Referências")]
    [SerializeField] private RectTransform visual;

    [Header("Animação")]
    [SerializeField] private float hoverScale = 1.07f;
    [SerializeField] private float pressedScale = 0.93f;
    [SerializeField] private float animationSpeed = 15f;

    private Vector3 originalScale;
    private bool isHovered;
    private bool isPressed;
    private Button button;

    private void Awake()
    {
        originalScale = visual.localScale;
        button = GetComponent<Button>();
    }

    private void Update()
    {
        float targetScale = 1f;

        if (button.IsInteractable())
        {
            if (isPressed)
                targetScale = pressedScale;
            else if (isHovered)
                targetScale = hoverScale;
        }
        else
        {
            isHovered = false;
            isPressed = false;
        }

        visual.localScale = Vector3.Lerp(
            visual.localScale,
            originalScale * targetScale,
            1f - Mathf.Exp(-animationSpeed * Time.unscaledDeltaTime)
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        isPressed = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left
            && button.IsInteractable())
        {
            isPressed = true;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
    }

    private void OnDisable()
    {
        isHovered = false;
        isPressed = false;

        if (visual != null)
            visual.localScale = originalScale;
    }
}
