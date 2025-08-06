using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    public TextMeshProUGUI failedText;
    public string levelSelectSceneName = "LevelSelect";

    void Start()
    {
        gameObject.SetActive(false); 
    }

    public void ShowMissionFailed(string reason)
    {
        gameObject.SetActive(true);
        if (failedText != null)
            failedText.text = reason;
        Time.timeScale = 0f; // pause game
    }

    public void OnReplyButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnBackToSelectButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelSelectSceneName);
    }
}
