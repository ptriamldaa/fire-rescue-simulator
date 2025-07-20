using UnityEngine;

public class CameraFollowTarget : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 8, -5); 
    public float followSpeed = 5f;

    [Header("Camera Angle")]
    public float tiltAngle = 20f; // sudut miring kamera

    void LateUpdate()
    {
        if (target == null) return;

        // Selalu di belakang mobil mengikuti rotasi mobil
        Vector3 targetPosition = target.position + target.rotation * offset;
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);

        // Kamera menghadap ke arah mobil, tapi tetap punya tilt (miring ke bawah)
        Quaternion lookRotation = Quaternion.LookRotation(target.position - transform.position);
        Quaternion tiltRotation = Quaternion.Euler(tiltAngle, lookRotation.eulerAngles.y, 0);
        transform.rotation = tiltRotation;
    }
}
