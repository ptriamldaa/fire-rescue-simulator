using UnityEngine;
using UnityEngine.SceneManagement; // untuk cek scene
using TMPro;

public class TimerManager : MonoBehaviour
{
    public float timeLeft = 120f;
    public TextMeshProUGUI timerText;
    public bool isRunning = false;
    public FireGameManager fireGameManager;

    void Start()
    {
        SetTimeByScene();
    }

    void SetTimeByScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName.Contains("Level1_APAR"))
            timeLeft = 60f;  // Level 1 = 1 menit
        else if (sceneName.Contains("Level2_APAR"))
            timeLeft = 120f; // Level 2 = 2 menit
        else if (sceneName.Contains("Level3_MOBIL"))
            timeLeft = 300f; // Level 3 = 5 menit
        else
            timeLeft = 120f; // default
    }

    public void StartTimer()
    {
        isRunning = true;
    }

    public void StopTimer()
    {
        isRunning = false;
        Debug.Log("Timer berhenti karena semua api padam!");
    }

    void Update()
    {
        if (!isRunning) return;

        timeLeft -= Time.deltaTime;

        int minutes = Mathf.FloorToInt(timeLeft / 60f);
        int seconds = Mathf.FloorToInt(timeLeft % 60f);

        timerText.text = $"Timer: {minutes:00}:{seconds:00}";

        if (timeLeft <= 0)
        {
            isRunning = false;
            timeLeft = 0;
            timerText.text = "Timer: 00:00";
            Debug.Log("Waktu habis, gagal!");

            if (fireGameManager != null)
            {
                fireGameManager.MissionFailed();
            }
        }
    }
}
