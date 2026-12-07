using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GraffitiProgressManager : MonoBehaviour
{
    public GridManager gridManager;

    public Slider progressSlider;
    public TMP_Text percentageText;

    public float targetPercentage = 75f;

    void Start()
    {
        progressSlider.maxValue = targetPercentage;
        UpdateProgress();
    }

    public void UpdateProgress()
    {
        float percentage =
            gridManager.GetCapturedPercentage();

        percentageText.text =
            percentage.ToString("F1") + "% / 75%";

        progressSlider.value = percentage;
    }
}