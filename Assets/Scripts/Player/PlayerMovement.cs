using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody rb;
    private Transform cameraTransform;

    

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
        else
        {
            Debug.LogWarning("Camera dengan tag 'MainCamera' tidak ditemukan di scene!");
            cameraTransform = transform;
        }
        Cursor.lockState = CursorLockMode.Locked;
    }

    void FixedUpdate()
    {
        if (cameraTransform == null) return;


        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Debug.Log("Vertical Input: " + moveZ);  // <-- Tambahan untuk cek

        Vector3 inputDirection = (cameraTransform.forward * moveZ + cameraTransform.right * moveX);
        inputDirection.y = 0f;

        if (inputDirection.sqrMagnitude > 0.01f)
        {
            Vector3 move = inputDirection.normalized * speed;
            rb.MovePosition(rb.position + move * Time.fixedDeltaTime);
        }
    }
}
