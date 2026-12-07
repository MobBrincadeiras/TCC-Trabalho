using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ConfigMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject configButtons;
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private TMP_Text titleText;

    [SerializeField] private MenuManager menuManager;

    private void Start()
    {
        ShowConfig();
    }

    public void ShowConfig()
    {
        configButtons.SetActive(true);
        creditsPanel.SetActive(false);

        titleText.text = "CONFIGURACOES";
    }

    public void ShowCredits()
    {
        configButtons.SetActive(false);
        creditsPanel.SetActive(true);

        titleText.text = "CREDITOS";
    }

    public void CloseOrReturn()
    {
        if (creditsPanel.activeSelf)
        {
            ShowConfig();
        }
        else
        {
            menuManager.CloseConfig();
        }
    }
}
