using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int pointValue = 10;
    public float spinSpeed = 100f;
    public float floatAmplitude = 0.2f;
    public float floatFrequency = 2f;

    private Vector3 startPos;

    void Start()
    {
        // Menyimpan posisi awal saat item baru di-spawn
        startPos = transform.position;
    }

    void Update()
    {
        // 1. Logika Berputar
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime);

        // 2. Logika Mengambang (Naik-turun menggunakan gelombang Sinus)
        Vector3 tempPos = startPos;
        tempPos.y += Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = tempPos;
    }
}