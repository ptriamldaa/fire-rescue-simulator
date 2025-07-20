using UnityEngine;

public class AparSpray : MonoBehaviour
{
    public ParticleSystem sprayEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (!sprayEffect.isPlaying)
            {
                sprayEffect.Play();
            }
        }
    }
}
