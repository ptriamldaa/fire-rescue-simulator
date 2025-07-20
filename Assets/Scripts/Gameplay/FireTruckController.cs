using UnityEngine;

public class FireTruckController : MonoBehaviour
{
    public float speed = 10f;
    public float rotationSpeed = 100f;

    [Header("Camera Settings")]
    public Transform cameraRig; // Main Camera langsung atau rig tanpa rotasi tambahan
    public Vector3 cameraOffset = new Vector3(0f, 9f, -5f); // Sesuaikan supaya mobil pas di layar

    [HideInInspector]
    public bool useMouseRotation = true;

    void Update()
    {
        // Gerakan mobil
        float move = Input.GetAxis("Vertical") * speed * Time.deltaTime;
        float turn = Input.GetAxis("Horizontal") * rotationSpeed * Time.deltaTime;

        transform.Translate(Vector3.forward * move);
        transform.Rotate(Vector3.up * turn);

        // Kamera selalu di posisi offset, mengikuti mobil, selalu center
        if (cameraRig != null)
        {
            // Posisi selalu di belakang mobil (local space), biar gak geser saat belok
            cameraRig.position = transform.TransformPoint(cameraOffset);

            // Kamera selalu lihat mobil (bukan hanya ikuti rotasi)
            cameraRig.LookAt(transform.position + Vector3.up * 2f);
        }

        // Hanya bisa rotasi pakai keyboard A/D, bukan mouse saat di FireZone
        if (useMouseRotation)
            transform.Rotate(Vector3.up, turn);

        if (cameraRig != null)
        {
            cameraRig.position = transform.TransformPoint(cameraOffset);
            cameraRig.LookAt(transform.position + Vector3.up * 2f);
        }
    }
}
