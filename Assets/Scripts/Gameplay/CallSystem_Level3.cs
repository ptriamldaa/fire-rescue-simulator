using UnityEngine;
using TMPro;

public class CallSystem_Level3 : MonoBehaviour
{
    [Header("UI")]
    public GameObject callPanel;
    public TextMeshProUGUI infoText;

    [Header("Gameplay")]
    public GameObject playerFPS;
    public GameObject fireTruckGroup;
    public GameObject aparObject;            
    public GameObject timerBackground;
    public TimerManager timerManager;
    public FireGameManager fireGameManager;

    [Header("Fire Settings")]
    public FireGroupManager[] fireGroups;

    [Header("Call Settings")]
    public float callDelay = 60f;

    [Header("Audio Settings")]
    public AudioSource phoneAudio;      // Suara dering telepon
    public AudioSource sirenAudio;      // Suara sirine mobil
    public AudioSource waterAudio;      // Suara air semprot

    private float timer = 0f;
    private bool isCalling = false;

    public GameObject player;

    void Start()
    {
        if (fireTruckGroup != null) fireTruckGroup.SetActive(false);
        if (playerFPS != null) playerFPS.SetActive(true);
        if (aparObject != null) aparObject.SetActive(false);
        if (player != null) player.SetActive(true);

        // Pastikan semua audio mati di awal
        if (phoneAudio != null) phoneAudio.Stop();
        if (sirenAudio != null) sirenAudio.Stop();
        if (waterAudio != null) waterAudio.Stop();
    }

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

                // Mainkan suara telepon
                if (phoneAudio != null)
                {
                    phoneAudio.loop = true;
                    phoneAudio.Play();
                }
            }
        }

        // Suara air: aktif hanya saat klik kanan (Mouse1)
        if (Input.GetMouseButton(1))
        {
            if (waterAudio != null && !waterAudio.isPlaying)
            {
                waterAudio.loop = true;
                waterAudio.Play();
            }
        }
        else
        {
            if (waterAudio != null && waterAudio.isPlaying)
            {
                waterAudio.Stop();
            }
        }
    }

    public void AcceptCall()
    {
        // Matikan UI call
        callPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Matikan suara telepon, hidupkan sirine
        if (phoneAudio != null) phoneAudio.Stop();
        if (sirenAudio != null)
        {
            sirenAudio.loop = true;
            sirenAudio.Play();
        }

        // Ubah player dari FPS ke mobil
        if (playerFPS != null) playerFPS.SetActive(false);
        if (fireTruckGroup != null) fireTruckGroup.SetActive(true);
        if (aparObject != null) aparObject.SetActive(false);
        if (timerBackground != null) timerBackground.SetActive(true);

        if (player != null) player.SetActive(false);

        // Nyalakan api
        foreach (FireGroupManager group in fireGroups)
        {
            group.gameManager = fireGameManager;
            foreach (FireUnitController unit in group.fireUnits)
            {
                unit.StartFire();
            }
        }

        // Mulai timer & misi
        timerManager.StartTimer();
        fireGameManager.StartMission(fireGroups.Length);

        infoText.text = "Misi dimulai! Arahkan mobil ke lokasi dan padamkan api!";
        Invoke(nameof(ClearInfo), 5f);

        fireTruckGroup.SetActive(true);
    }

    public void DeclineCall()
    {
        callPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isCalling = false;
        timer = 0f;

        // Matikan suara telepon kalau decline
        if (phoneAudio != null) phoneAudio.Stop();
    }

    void ClearInfo()
    {
        infoText.text = "";
    }
}
