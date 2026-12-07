using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private string PongScene;
    [SerializeField] private string ShooterScene;

    [SerializeField] private GameObject PlayPainel;
    [SerializeField] private GameObject MenuPainel;
    [SerializeField] private GameObject ConfigPainel;
    [SerializeField] private GameObject MascotObject;

    [SerializeField] private MenuTransitionManager transitionManager;

    [SerializeField] private TMP_Text MoneyText;
    [SerializeField] private TMP_Text pongRecordText;
    [SerializeField] private TMP_Text shooterRecordText;
    [SerializeField] private TMP_Text tapperRecordText;
    [SerializeField] private TMP_Text graffitiRecordText;
    [SerializeField] private TMP_Text froggerRecordText;


    private void Start()
    {
        UpdatePlayerData();
    }

    public void UpdatePlayerData()
    {

        MoneyText.text = PlayerData.Money.ToString();

        pongRecordText.text = "Recorde: " + PlayerData.PongRecord;

        shooterRecordText.text = "Recorde: " + PlayerData.ShooterRecord.ToString();

        tapperRecordText.text = "Recorde: " + PlayerData.TapperRecord.ToString();

        graffitiRecordText.text = "Recorde: " + PlayerData.GraffitiRecord.ToString();

        froggerRecordText.text = "Recorde: " + PlayerData.FroggerRecord.ToString();

    }

    public void StartPong()
    {
        PlayerData.SaveExpSnapshot();

        Time.timeScale = 1f;
        SceneManager.LoadScene(PongScene);
    }

    public void StartShooter()
    {
        PlayerData.SaveExpSnapshot();

        Time.timeScale = 1f;
        SceneManager.LoadScene(ShooterScene);
    }

    public void StartTapper()
    {
        PlayerData.SaveExpSnapshot();

        Time.timeScale = 1f;
        SceneManager.LoadScene("DripShop");
    }

    public void StartGraffiti()
    {
        PlayerData.SaveExpSnapshot();

        Time.timeScale = 1f;
        SceneManager.LoadScene("Graffiti");
    }

    public void StartFrogger()
    {
        PlayerData.SaveExpSnapshot();

        Time.timeScale = 1f;
        SceneManager.LoadScene("StreetHopper");
    }

    public void OpenConfig()
    {
        transitionManager.OpenConfig();
    }

    public void CloseConfig()
    {
        transitionManager.CloseConfig();
    }

    public void OpenPlay()
    {
        transitionManager.OpenPlay();
    }

    public void ClosePlay()
    {
        transitionManager.ClosePlay();
    }

    public void ExitGame()
    {
        Debug.Log("sair");
        Application.Quit();
    }

    public void ResetProgress()
    {
        PlayerData.ResetProgress();

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}