using UnityEngine;

public class AparRaycast : MonoBehaviour
{

    public float range = 10f;
    public ParticleSystem sprayEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(1)) // Tahan klik kiri
        {
            if (!sprayEffect.isPlaying)
            {
                sprayEffect.Play();
            }

            Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, range))
            {
                if (hit.collider.CompareTag("Fire"))
                {
                    FireUnitController fireUnit = hit.collider.GetComponentInParent<FireUnitController>();
                    if (fireUnit != null)
                    {
                        fireUnit.Spray();
                    }
                }
            }
        }
        else
        {
            sprayEffect.Stop(); 
        }
    }
}
