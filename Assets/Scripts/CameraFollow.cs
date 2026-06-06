using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Drag objek Player ke sini
    public Vector3 offset = new Vector3(0, 10, -5); // Jarak dan sudut kamera

    void LateUpdate()
    {
        if (target != null)
        {
            transform.position = target.position + offset;
        }
    }
}