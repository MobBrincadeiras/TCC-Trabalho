using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GraffitiManager : MonoBehaviour
{
    public GridManager gridManager;
    public GraffitiPlayerController player;
    public Drones drone;
    public GraffitiProgressManager progressManager;
    public Drones dronePrefab;
    public GraffitiScoreManager scoreManager;
    public StageClearManager stageClearManager;
    public CountdownManager countdownManager;
    public GameObject gameOverPanel;
    public GameObject LifeHUD;
    public GameObject PercentageHUD;
    public GameObject gridPlacement;
    public Transform dronesContainer;
    public GameObject PlayerObject;
    public GameObject HUDObject;

    public TMP_Text stageText;
    public TMP_Text finalScoreText;
    public TMP_Text finalStageText;
    public TMP_Text recordText;
    public TMP_Text moneyText;
    public TMP_Text expText;
    public TMP_Text levelText;
    public TMP_Text scoreText;

    private bool gameEnded = false;
    private bool isChangingStage = false;

    private List<Drones> activeDrones = new List<Drones>();

    public int CurrentStage { get; private set; } = 1;

    public float initialDroneSpeed = 3f;
    public float speedIncrease = 0.3f;
    public float maxDroneSpeed = 8f;
    public float moneyPerPoint = 0.1f;
    public float expPerPoint = 0.2f;

    void Start()
    {
        gameOverPanel.SetActive(false);
        gameEnded = false;

        activeDrones.Add(drone);

        drone.speed = initialDroneSpeed;

        UpdateDroneReferences();

        UpdateStageHUD();
    }

    public void CheckStageCompletion()
    {
        if (gameEnded || isChangingStage)
            return;

        float percentage =
            gridManager.GetCapturedPercentage();

        if (percentage >= progressManager.targetPercentage)
        {
            isChangingStage = true;

            StartCoroutine(StageTransition());
        }
    }

    IEnumerator StageTransition()
    {
        Time.timeScale = 0f;

        int previousScore = scoreManager.CurrentScore;

        scoreManager.AddStageBonus();

        int bonus = scoreManager.CurrentScore - previousScore;

        yield return StartCoroutine(
            stageClearManager.PlayStageClear(bonus)
        );

        if (gameEnded)
        {
            isChangingStage = false;
            yield break;
        }

        NextStage();

        countdownManager.StartCountdown();

        yield return new WaitUntil(
            () => !CountdownManager.IsCountingDown
        );

        isChangingStage = false;
    }

    void NextStage()
    {
        CurrentStage++;

        gridManager.ResetGrid();
        player.ResetPlayer();

        foreach (Drones currentDrone in activeDrones)
        {
            currentDrone.ResetDrone();

            int x = Random.Range(1, gridManager.width - 1);
            int y = Random.Range(1, gridManager.height - 1);

            currentDrone.transform.position =
                gridManager.GridToWorld(x, y);
        }

        SpawnDrone();

        float newSpeed = Mathf.Min(
            initialDroneSpeed +
            (CurrentStage - 1) * speedIncrease,
            maxDroneSpeed
        );

        foreach (Drones currentDrone in activeDrones)
        {
            currentDrone.speed = newSpeed;
        }

        progressManager.UpdateProgress();

        UpdateStageHUD();
    }

    void UpdateStageHUD()
    {
        stageText.text = "STAGE " + CurrentStage;
    }

    void SpawnDrone()
    {
        int x = Random.Range(1, gridManager.width - 1);
        int y = Random.Range(1, gridManager.height - 1);

        Vector3 spawnPosition = gridManager.GridToWorld(x, y);

        Drones newDrone = Instantiate(
            dronePrefab,
            spawnPosition,
            Quaternion.identity,
            dronesContainer
        );

        newDrone.gridManager = gridManager;
        newDrone.player = player;

        activeDrones.Add(newDrone);

        UpdateDroneReferences();
    }

    void UpdateDroneReferences()
    {
        gridManager.drones = new Transform[activeDrones.Count];

        for (int i = 0; i < activeDrones.Count; i++)
        {
            gridManager.drones[i] = activeDrones[i].transform;
        }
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

        PlayerData.UpdateGraffitiRecord(score);
        PlayerData.AddMoney(moneyEarned);
        PlayerData.AddExperience(expEarned);

        finalScoreText.text = score.ToString();
        finalStageText.text = CurrentStage.ToString();
        recordText.text = "Recorde: " + PlayerData.GraffitiRecord.ToString();
        moneyText.text = "+" + moneyEarned;
        expText.text = "+" + expEarned;

        HUDObject.SetActive(false);
        LifeHUD.SetActive(false);
        PercentageHUD.SetActive(false);
        levelText.gameObject.SetActive(false);
        scoreText.gameObject.SetActive(false);
        gridPlacement.SetActive(false);
        dronesContainer.gameObject.SetActive(false);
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

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("Menu");
    }
}
