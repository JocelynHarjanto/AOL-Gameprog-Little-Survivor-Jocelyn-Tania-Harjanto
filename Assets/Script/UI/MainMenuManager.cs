using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class MainMenuManager : MonoBehaviour
{
    [Header("Main Menu")]
    public GameObject PlayButton;
    public GameObject QuitButton;
    public GameObject Loadingtxt;
    public GameObject LoadingBar;

    public Slider loadingBar;

    [Header("Scene")]
    public string gameSceneName = "GameScene";

    void Start()
    {
        Time.timeScale = 1f;

        PlayButton.SetActive(true);

        Loadingtxt.SetActive(false);
        LoadingBar.SetActive(false);

        loadingBar.value = 0f;
    }

    public void PlayGame()
    {
        PlayButton.SetActive(false);
        QuitButton.SetActive(false);

        Loadingtxt.SetActive(true);
        LoadingBar.SetActive(true);

        StartCoroutine(LoadGame());
    }

    IEnumerator LoadGame()
    {
        float progress = 0f;

        while (progress < 1f)
        {
            progress += Time.deltaTime / 2f;

            loadingBar.value = progress;

            yield return null;
        }

        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
