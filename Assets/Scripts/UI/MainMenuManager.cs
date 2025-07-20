using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public string levelToLoad = "LevelSelect";
    public GameObject aboutPanel;

    public void PlayGame()
    {
        SceneManager.LoadScene(levelToLoad);
    }

    public void ShowAbout()
    {
        if (aboutPanel != null)
            aboutPanel.SetActive(true);
    }

    public void CloseAbout()
    {
        if (aboutPanel != null)
            aboutPanel.SetActive(false);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
