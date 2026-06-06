using UnityEngine;
using UnityEngine.AI;

public class PlayerMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    private Camera mainCamera;

    public GameObject collectParticlePrefab;
    public AudioClip collectSound;

    void Start()
    {
        // Mengambil referensi komponen
        agent = GetComponent<NavMeshAgent>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        // Mendeteksi sentuhan layar (Android)
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                MoveToPosition(touch.position);
            }
        }
        // Mendeteksi klik kiri mouse (Untuk testing di Unity Editor)
        else if (Input.GetMouseButtonDown(0))
        {
            MoveToPosition(Input.mousePosition);
        }
    }

    void MoveToPosition(Vector2 screenPosition)
    {
        // Menembakkan ray dari kamera ke titik yang disentuh di layar
        Ray ray = mainCamera.ScreenPointToRay(screenPosition);
        RaycastHit hit;

        // Jika ray mengenai objek dengan collider (misal: Floor)
        if (Physics.Raycast(ray, out hit))
        {
            // Perintahkan NavMeshAgent untuk bergerak ke titik tersebut
            agent.SetDestination(hit.point);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Collectible item = other.GetComponent<Collectible>();
        if (item != null)
        {
            // 1. Tambah Skor
            GameManager.Instance.AddScore(item.pointValue);
            
            // 2. Mainkan Particle Effect
            if (collectParticlePrefab != null)
            {
                Instantiate(collectParticlePrefab, other.transform.position, Quaternion.identity);
            }

            // 3. Mainkan Sound Effect (PlayClipAtPoint aman karena objek item akan dihancurkan)
            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(collectSound, Camera.main.transform.position);
            }

            // 4. Hancurkan item
            Destroy(other.gameObject);
        }
    }
}