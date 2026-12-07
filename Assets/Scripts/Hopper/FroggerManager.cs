using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class FroggerManager : MonoBehaviour
{
    public FroggerScoreManager scoreManager;

    public GameObject gameOverPanel;
    public GameObject heartsContainer;
    public GameObject terrainContainer;
    public GameObject PlayerObject;

    public TMP_Text scoreText;
    public TMP_Text finalScoreText;
    public TMP_Text recordText;
    public TMP_Text moneyText;
    public TMP_Text expText;

    public float moneyPerPoint = 0.1f;
    public float expPerPoint = 0.2f;

    private bool gameEnded = false;

    void Start()
    {
        gameEnded = false;

        gameOverPanel.SetActive(false);
    }

    public void EndGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        int score = scoreManager.CurrentScore;

        int moneyEarned = Mathf.FloorToInt(
            score * moneyPerPoint
        );

        int expEarned = Mathf.FloorToInt(
            score * expPerPoint
        );

        PlayerData.UpdateFroggerRecord(score);
        PlayerData.AddMoney(moneyEarned);
        PlayerData.AddExperience(expEarned);

        finalScoreText.text = "Pontuação: " + score.ToString();
        recordText.text = "Recorde: " + PlayerData.FroggerRecord.ToString();
        moneyText.text = "Dinheiro: +" + moneyEarned;
        expText.text = "+" + expEarned + " EXP";

        heartsContainer.SetActive(false);
        scoreText.gameObject.SetActive(false);
        terrainContainer.SetActive(false);
        PlayerObject.SetActive(false);

        gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void Retry()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void Menu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("Menu");
    }
}