using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class NeonShooterManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public GameObject crosshair;
    public GameObject targets;
    public GameObject barriers;
    public GameObject heartsContainer;
    public GameObject scoreContainer;

    public TMP_Text finalScoreText;
    public TMP_Text timerText;
    public TMP_Text recordText;
    public TMP_Text moneyText;
    public TMP_Text expText;

    public float moneyPerPoint = 0.1f;
    public float expPerPoint = 0.2f;

    private ShootScoreManager scoreManager;
    private ShootLifeManager lifeManager;

    public float gameDuration = 45f;
    private float remainingTime;

    private bool gameEnded = false;

    void Start()
    {
        scoreManager = GetComponent<ShootScoreManager>();
        lifeManager = GetComponent<ShootLifeManager>();

        gameEnded = false;

        remainingTime = gameDuration;
        UpdateTimer();

        gameOverPanel.SetActive(false);

    }

    void Update()
    {
        if (gameEnded)
            return;

        if (lifeManager.IsGameOver)
        {
            EndGame();
            return;
        }

        remainingTime -= Time.deltaTime;

        remainingTime = Mathf.Max(0f, remainingTime);

        UpdateTimer();

        if (remainingTime <= 0f)
        {
            EndGame();
        }
    }

    public void EndGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;
        GetComponent<TargetSpawner>().enabled = false;
        GetComponent<ShootingController>().enabled = false;

        timerText.gameObject.SetActive(false);

        int score = scoreManager.CurrentScore;

        int moneyEarned = Mathf.FloorToInt(score * moneyPerPoint);
        int expEarned = Mathf.FloorToInt(score * expPerPoint);

        PlayerData.UpdateShooterRecord(score);
        PlayerData.AddMoney(moneyEarned);
        PlayerData.AddExperience(expEarned);

        finalScoreText.text = score.ToString();
        recordText.text = "Recorde: " + PlayerData.ShooterRecord.ToString();
        moneyText.text = "+" + moneyEarned.ToString();
        expText.text = "+" + expEarned.ToString();

        crosshair.SetActive(false);
        targets.SetActive(false);
        barriers.SetActive(false);

        scoreContainer.SetActive(false);
        heartsContainer.SetActive(false);

        Cursor.visible = true;

        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    public void UpdateTimer()
    {
        int totalSeconds = Mathf.CeilToInt(remainingTime);

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}
