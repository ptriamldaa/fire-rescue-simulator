using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    private AudioSource audioSource;

    [Header("Fade Settings")]
    public float fadeDuration = 1.5f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            audioSource = GetComponent<AudioSource>();

            if (!audioSource.isPlaying)
                audioSource.Play();

            // Fade in hanya sekali saat pertama kali muncul
            StartCoroutine(FadeIn());

            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Fade out hanya jika kembali ke menu utama
        if (scene.name.Contains("Menu"))
        {
            StartCoroutine(FadeOut());
        }
        else
        {
            // Pastikan musik terus lanjut tanpa restart
            if (!audioSource.isPlaying)
                audioSource.Play();
        }
    }

    IEnumerator FadeOut()
    {
        float startVolume = audioSource.volume;

        while (audioSource.volume > 0f)
        {
            audioSource.volume -= startVolume * Time.deltaTime / fadeDuration;
            yield return null;
        }

        audioSource.volume = 0f;
        audioSource.Stop();
    }

    IEnumerator FadeIn()
    {
        audioSource.volume = 0f;
        float targetVolume = 1f;

        if (!audioSource.isPlaying)
            audioSource.Play();

        while (audioSource.volume < targetVolume)
        {
            audioSource.volume += Time.deltaTime / fadeDuration;
            yield return null;
        }

        audioSource.volume = targetVolume;
    }
}
