using UnityEngine;

public enum GameState
{
    Tutorial,
    Playing
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameState currentState;

    [Header("Tutorial")]
    public GameObject Tutorial;

    [Header("Gameplay")]
    public GameObject Player;
    public GameObject EnemySpawner;
    public GameObject PowerUpSpawner;
    public GameObject Life;

    [Header("UI")]
    public GameObject ScoreText;
    public GameObject PauseButton;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        StartTutorial();
    }

    public void StartTutorial()
    {
        currentState = GameState.Tutorial;

        Tutorial.SetActive(true);

        Player.SetActive(false);
        EnemySpawner.SetActive(false);
        PowerUpSpawner.SetActive(false);

        ScoreText.SetActive(false);
        PauseButton.SetActive(false);
        Life.SetActive(false);
        Time.timeScale = 0f;
    }

    public void StartGame()
    {
        currentState = GameState.Playing;

        Tutorial.SetActive(false);

        Player.SetActive(true);
        EnemySpawner.SetActive(true);
        PowerUpSpawner.SetActive(true);

        ScoreText.SetActive(true);
        PauseButton.SetActive(true);
        Life.SetActive(true);
        Time.timeScale = 1f;
    }
}