using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelector : MonoBehaviour
{
    public void LoadEasy()
    {
        SceneManager.LoadScene("Level1_APAR");
    }

    public void LoadMedium()
    {
        SceneManager.LoadScene("Level2_APAR");
    }

    public void LoadHard()
    {
        SceneManager.LoadScene("Level3_MOBIL");
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
