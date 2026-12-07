using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TapperManager : MonoBehaviour
{
    public TapperScoreManager scoreManager;
    public TapperLifeManager lifeManager;

    public GameObject gameOverPanel;
    public GameObject Player;
    public GameObject Counters;
    public GameObject EnemysPos;
    public GameObject boxContainer;
    public GameObject heartsContainer;
    public GameObject scoreContainer;

    public TMP_Text finalScoreText;
    public TMP_Text recordText;
    public TMP_Text moneyText;
    public TMP_Text expText;

    public float moneyPerPoint = 0.1f;
    public float expPerPoint = 0.2f;

    private bool gameEnded = false;

    void Start()
    {
        Time.timeScale = 1f;
        gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (!gameEnded && lifeManager.IsGameOver)
        {
            EndGame();
        }
    }

    public void EndGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        int score = scoreManager.CurrentScore;

        int moneyEarned =
            Mathf.FloorToInt(score * moneyPerPoint);

        int expEarned =
            Mathf.FloorToInt(score * expPerPoint);

        PlayerData.UpdateTapperRecord(score);
        PlayerData.AddMoney(moneyEarned);
        PlayerData.AddExperience(expEarned);

        finalScoreText.text = score.ToString();
        recordText.text = "Recorde: " + PlayerData.TapperRecord.ToString();
        moneyText.text = "+" + moneyEarned;
        expText.text = "+" + expEarned;

        scoreManager.gameObject.SetActive(false);
        heartsContainer.SetActive(false);

        scoreContainer.SetActive(false);
        gameOverPanel.SetActive(true);
        Player.SetActive(false);
        Counters.SetActive(false);
        EnemysPos.SetActive(false);
        boxContainer.SetActive(false);

        Time.timeScale = 0f;
    }

    public void Retry()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}
