using UnityEngine;

public class FireUnitController : MonoBehaviour
{
    public ParticleSystem fireEffect;
    public AudioSource fireSound;
    public float shrinkSpeed = 0.5f;
    public FireGroupManager groupManager;

    private float scale = 1f;
    private bool isSprayed = false;
    private bool isExtinguished = false;
    private bool isStarted = false;

    void Start()
    {
        scale = 1f;
        isSprayed = false;
        isExtinguished = false;
        isStarted = false;

        if (fireEffect != null)
        {
            var main = fireEffect.main;
            main.startSize = scale;
            fireEffect.Stop(); // ⛔ api tidak nyala dulu
        }

        if (fireSound != null)
        {
            fireSound.volume = 1f;
            fireSound.Stop(); // ⛔ suara juga belum nyala
        }
    }

    void Update()
    {
        if (!isStarted || isExtinguished) return;

        if (isSprayed)
        {
            scale = Mathf.Clamp01(scale - Time.deltaTime * shrinkSpeed);

            if (fireEffect != null)
            {
                var main = fireEffect.main;
                main.startSize = scale;
            }

            if (fireSound != null && fireSound.volume > 0f)
            {
                fireSound.volume -= Time.deltaTime * 1.5f;
            }

            if (scale <= 0.05f)
            {
                Extinguish();
            }
        }

        isSprayed = false;
    }

    public void StartFire()
    {
        if (fireEffect != null)
        {
            var main = fireEffect.main;
            main.startSize = 1f;
            fireEffect.Play();
        }

        if (fireSound != null)
        {
            fireSound.volume = 1f;
            fireSound.Play();
        }

        scale = 1f;
        isSprayed = false;
        isExtinguished = false;
        isStarted = true;

        Debug.Log($"🔥 {gameObject.name} menyala.");
    }

    public void Spray()
    {
        if (!isStarted || isExtinguished) return;

        isSprayed = true;
    }

    public bool IsExtinguished()
    {
        return isExtinguished;
    }

    void Extinguish()
    {
        isExtinguished = true;
        isStarted = false;

        if (fireEffect != null) fireEffect.Stop();
        if (fireSound != null) fireSound.Stop();

        Debug.Log($"✅ {gameObject.name} padam.");

        if (groupManager != null)
        {
            groupManager.ReportUnitExtinguished();
        }
    }
}
