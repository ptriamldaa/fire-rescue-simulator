using UnityEngine;

public class HoseRaycast : MonoBehaviour
{
    public float range = 15f;
    public ParticleSystem waterSpray;
    public Transform rayOrigin;         // Titik asal ray (ujung nozzle)
    public float extinguishRate = 4f; // Lebih cepat dari default

    void Start()
    {
        // Cari rayOrigin otomatis kalau belum di-assign
        if (rayOrigin == null)
            rayOrigin = transform;

        if (waterSpray != null)
            waterSpray.Stop();
    }

    void Update()
    {
        if (Input.GetMouseButton(1)) // Klik kanan tahan untuk semprot
        {
            if (!waterSpray.isPlaying)
                waterSpray.Play();

            Ray ray = new Ray(rayOrigin.position, rayOrigin.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, range))
            {
                Debug.Log("Raycast kena: " + hit.collider.name);

                if (hit.collider.CompareTag("Fire"))
                {
                    FireUnitController fireUnit = hit.collider.GetComponentInParent<FireUnitController>();
                    if (fireUnit != null)
                    {
                        fireUnit.Spray();      // Semprot yang kena
                        fireUnit.shrinkSpeed = extinguishRate; // Biar padam lebih cepat
                    }
                }
            }
        }
        else
        {
            if (waterSpray != null)
                waterSpray.Stop();
        }
    }
}
