using UnityEngine;

// Main Camera'ya ekle. Target alanına Ball'u sürükle.
// Kamera topu sadece AŞAĞI doğru takip eder (Helix Jump'taki gibi).
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 4f, -8f);
    [SerializeField] private float smoothSpeed = 6f;

    private float lowestY;

    private void Start()
    {
        lowestY = target.position.y;
        transform.position = target.position + offset;
        transform.LookAt(target.position + Vector3.down * 2f);
    }

    private void LateUpdate()
    {
        lowestY = Mathf.Min(lowestY, target.position.y);
        Vector3 desired = new Vector3(target.position.x, lowestY, target.position.z) + offset;
        transform.position = Vector3.Lerp(transform.position, desired, smoothSpeed * Time.deltaTime);
    }
}
