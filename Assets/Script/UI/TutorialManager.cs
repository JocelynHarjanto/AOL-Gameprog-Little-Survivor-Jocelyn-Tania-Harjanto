using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialManager : MonoBehaviour
{
    public GameObject page1Tutorial;
    public GameObject page2Tutorial;

    public void NextPage()
    {
        page1Tutorial.SetActive(false);
        page2Tutorial.SetActive(true);
    }

    public void BackPage()
    {
        page2Tutorial.SetActive(false);
        page1Tutorial.SetActive(true);
    }

    public void PlayGame()
    {
        GameManager.Instance.StartGame();
    }

    public void SkipTutorial()
    {
        GameManager.Instance.StartGame();
    }

    public void ExitTutorial()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
}
