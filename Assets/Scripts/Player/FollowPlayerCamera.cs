using UnityEngine;

public class FollowPlayerCamera : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0f, 1.6f, 0.1f);
    public float sensitivity = 2f;

    private float yaw = 0f;
    private float pitch = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        yaw = transform.eulerAngles.y;
    }

    void Update()
    {
        if (player == null) return;

        // Ambil input mouse X/Y
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        yaw += mouseX;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -60f, 60f);

        // Posisi kamera di offset
        transform.position = player.position + Quaternion.Euler(0f, yaw, 0f) * offset;

        // Rotasi kamera sesuai pitch (atas-bawah) dan yaw
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        // Player ikut rotasi yaw (kiri-kanan)
        player.rotation = Quaternion.Euler(0f, yaw, 0f);
    }
}
