using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MissionFailedUI : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public GameObject retryButton;
    public GameObject levelSelectButton;

    void OnEnable()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (titleText != null)
            titleText.text = "Misi Gagal! Waktu habis.";

        retryButton.SetActive(true);
        levelSelectButton.SetActive(true);
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LevelSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelect");
    }
}
