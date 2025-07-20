using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public static bool isMissionComplete = false;

    public GameObject pausePanel;
    public GameObject confirmPanel;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isMissionComplete)
        {
            if (!pausePanel.activeSelf)
                PauseGame();
            else
                ResumeGame();
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OpenConfirm()
    {
        confirmPanel.SetActive(true);
        pausePanel.SetActive(false);
    }

    public void CloseConfirm()
    {
        confirmPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void RestartLevel()
    {
        isMissionComplete = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        isMissionComplete = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
