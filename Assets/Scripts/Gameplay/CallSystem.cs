using UnityEngine;
using TMPro;

public class CallSystem : MonoBehaviour
{
    public GameObject callPanel;
    public GameObject fireGroup;
    public TimerManager timerManager;
    public TextMeshProUGUI infoText;
    public GameObject aparObject;
    public GameObject timerBackground;
    public FireGroupManager[] fireGroups;
    public FireGameManager fireGameManager;

    [Header("Call Sound")]
    public AudioSource phoneAudio; // Drag AudioSource ke sini di Inspector

    private float timer = 0f;
    public float callDelay = 60f;
    private bool isCalling = false;

    void Update()
    {
        if (!isCalling)
        {
            timer += Time.deltaTime;
            if (timer >= callDelay)
            {
                callPanel.SetActive(true);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                isCalling = true;

                // Play suara telepon kalau panel muncul
                if (phoneAudio != null && !phoneAudio.isPlaying)
                {
                    phoneAudio.loop = true; // Supaya berulang terus
                    phoneAudio.Play();
                }
            }
        }
    }

    public void AcceptCall()
    {
        callPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        StopPhoneSound(); // Hentikan suara

        aparObject.SetActive(true);
        fireGroup.SetActive(true);
        timerBackground.SetActive(true);

        foreach (FireGroupManager group in fireGroups)
        {
            group.gameManager = fireGameManager;

            foreach (FireUnitController unit in group.fireUnits)
            {
                unit.StartFire();
            }
        }

        timerManager.StartTimer();
        fireGameManager.StartMission(fireGroups.Length);

        infoText.text = "Misi dimulai! Padamkan api sekarang.";
        Invoke("ClearInfo", 5f);
    }

    public void DeclineCall()
    {
        callPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isCalling = false;
        timer = 0f;

        StopPhoneSound(); // Hentikan suara
    }

    void StopPhoneSound()
    {
        if (phoneAudio != null && phoneAudio.isPlaying)
        {
            phoneAudio.Stop();
            phoneAudio.loop = false;
        }
    }

    void ClearInfo()
    {
        infoText.text = "";
    }
}
