using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MissionCompleteUI : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI titleText;

    public GameObject nextLevelButton;
    public GameObject levelSelectButton;
    public GameObject backToMenuButton;

    public static bool isMissionComplete = false;

    public void ShowMissionComplete()
    {
        if (panel != null)
        {
            panel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Time.timeScale = 0f;
            isMissionComplete = true;

            UpdateButtonsAndText();
        }
    }

    void UpdateButtonsAndText()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        // Default: Semua tombol nonaktif dulu
        nextLevelButton.SetActive(false);
        levelSelectButton.SetActive(false);
        backToMenuButton.SetActive(false);

        if (sceneName == "Level1_APAR")
        {
            titleText.text = "Misi Berhasil!";
            nextLevelButton.SetActive(true);
            levelSelectButton.SetActive(true);
        }
        else if (sceneName == "Level2_APAR")
        {
            titleText.text = "Misi Berhasil!";
            nextLevelButton.SetActive(true);
            levelSelectButton.SetActive(true);
        }
        else if (sceneName == "Level3_MOBIL")
        {
            titleText.text = "Misi Berhasil! Semua level telah selesai.";
            levelSelectButton.SetActive(true);
            backToMenuButton.SetActive(true);
        }
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        isMissionComplete = false;

        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene == "Level1_APAR")
            SceneManager.LoadScene("Level2_APAR");
        else if (currentScene == "Level2_APAR")
            SceneManager.LoadScene("Level3_MOBIL");
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        isMissionComplete = false;
        SceneManager.LoadScene("MainMenu");
    }

    public void LevelSelect()
    {
        Time.timeScale = 1f;
        isMissionComplete = false;
        SceneManager.LoadScene("LevelSelect");
    }
}
