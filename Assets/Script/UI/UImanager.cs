using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;
using UnityEngine.UI;


public class UImanager : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject gameOverMenu;
    public CanvasGroup gameOverCanvas;
    public GameObject Pause;
    public GameObject ScoreText;
    public TMP_Text FinalScoretxt;
    public TMP_Text HighScoretxt;

    [Header("Health UI")]
    public Image[] hearts;

    public void PauseGame()
    {
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void GameOver()
    {
        Pause.SetActive(false);
        ScoreText.SetActive(false);

        gameOverMenu.SetActive(true);

        Time.timeScale = 0f;

        StartCoroutine(FadeGameOver());

        ScoreManager.Instance.SaveHighScore();

        FinalScoretxt.text =
            ScoreManager.Instance.score.ToString();
        HighScoretxt.text =
            PlayerPrefs.GetInt("HighScore", 0).ToString();
    }

    public void UpdateHearts(int currentHealth)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].enabled = i < currentHealth;
        }
    }
    IEnumerator FadeGameOver()
    {
        float timer = 0f;
        float duration = 1f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;

            gameOverCanvas.alpha =
                Mathf.Lerp(0f, 1f, timer / duration);

            yield return null;
        }

        gameOverCanvas.alpha = 1f;
    }

    public void MainMenu()
    {

        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenuScene");
    }
}
