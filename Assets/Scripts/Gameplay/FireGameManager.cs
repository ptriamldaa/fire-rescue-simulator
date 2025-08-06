using UnityEngine;
using TMPro;

public class FireGameManager : MonoBehaviour
{
    public TimerManager timerManager;
    public TextMeshProUGUI infoText;
    public TextMeshProUGUI scoreText;
    public GameObject scoreBackground;
    public GameObject missionCompletePanel;
    public GameObject missionFailedPanel;

    [Header("Score Settings")]
    public int scorePerFire = 10;

    private int totalFires = 0;
    private int extinguishedFires = 0;
    private bool missionComplete = false;
    public static int globalScore = 0;

    void Start()
    {
        if (scoreBackground != null)
            scoreBackground.SetActive(false);
    }

    public void StartMission(int fireGroupCount)
    {
        totalFires = fireGroupCount;
        extinguishedFires = 0;
        missionComplete = false;

        if (scoreBackground != null)
            scoreBackground.SetActive(true);

        if (scoreText != null)
            scoreText.text = $"Score: {globalScore}";

        Debug.Log($"🚒 Misi dimulai dengan {totalFires} titik api.");
    }

    public void ReportFireExtinguished()
    {
        extinguishedFires++;

        globalScore += scorePerFire;

        if (scoreText != null)
            scoreText.text = $"Score: {globalScore}";

        if (!missionComplete && extinguishedFires >= totalFires)
        {
            missionComplete = true;
            timerManager.StopTimer();
            infoText.text = "Misi berhasil!";

            if (missionCompletePanel != null)
                missionCompletePanel.SetActive(true);
        }
    }

    public void MissionFailed()
    {
        if (!missionComplete)
        {
            missionComplete = true;
            infoText.text = "Misi Gagal! Waktu habis.";

            if (missionFailedPanel != null)
                missionFailedPanel.SetActive(true); 
        }
    }

    public static void ResetScore()
    {
        globalScore = 0;
    }
}
