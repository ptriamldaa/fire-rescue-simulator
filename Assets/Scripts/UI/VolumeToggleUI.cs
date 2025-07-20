using UnityEngine;
using UnityEngine.UI;

public class VolumeToggleUI : MonoBehaviour
{
    public Sprite volumeOnIcon;
    public Sprite volumeOffIcon;
    public Image iconImage;

    private AudioSource musicSource;
    private bool isMuted = false;

    void Start()
    {
        // Cari AudioManager dari scene sebelumnya
        if (AudioManager.Instance != null)
        {
            musicSource = AudioManager.Instance.GetComponent<AudioSource>();
            isMuted = musicSource.mute;
        }

        UpdateIcon();
    }

    public void ToggleVolume()
    {
        if (musicSource == null) return;

        isMuted = !isMuted;
        musicSource.mute = isMuted;
        UpdateIcon();
    }

    void UpdateIcon()
    {
        if (iconImage == null) return;

        iconImage.sprite = isMuted ? volumeOffIcon : volumeOnIcon;
    }
}
