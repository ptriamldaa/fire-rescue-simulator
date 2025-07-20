using UnityEngine;
using TMPro;

public class FireGameManager : MonoBehaviour
{
    public TimerManager timerManager;
    public TextMeshProUGUI infoText;
    public TextMeshProUGUI scoreText;
    public GameObject scoreBackground;
    public GameObject missionCompletePanel;

    public int score = 0;
    public int scorePerFire = 10;
    private int totalFires = 0;
    private int extinguishedFires = 0;
    private bool missionComplete = false;

    public void StartMission(int fireGroupCount)
    {
        totalFires = fireGroupCount;
        extinguishedFires = 0;
        missionComplete = false;

        Debug.Log($"🚒 Misi dimulai dengan {totalFires} titik api.");
    }

    public void ReportFireExtinguished()
    {
        extinguishedFires++;
        score += scorePerFire;

        if (scoreText != null)
            scoreText.text = $"Score: {score}";

        if (!missionComplete && extinguishedFires >= totalFires)
        {
            missionComplete = true;
            timerManager.StopTimer();
            infoText.text = "Misi berhasil!";

            if (scoreBackground != null)
                scoreBackground.SetActive(true);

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
        }
    }

}
