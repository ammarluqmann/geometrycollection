using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int score = 0;
    
    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;

    [Header("Game Settings")]
    public float timeLeft = 60f;
    private bool isGameOver = false;

    [Header("Combo Momentum System")]
    public TextMeshProUGUI comboText;
    public Image comboBarFill;
    public int comboMultiplier = 1;
    public float baseComboTime = 3f; // Waktu awal kombo (3 detik)
    private float currentComboTime = 0f;
    private float maxCurrentComboTime = 3f;

    [Header("Random Spawner")]
    public GameObject[] collectiblePrefabs; // Masukkan 3 prefab item di sini
    public Vector2 spawnAreaMin = new Vector2(-4f, -4f); // Sesuaikan dengan ukuran lantaimu
    public Vector2 spawnAreaMax = new Vector2(4f, 4f);

    public GameObject mainMenuPanel;
    public static bool isRestart = false; // Menyimpan status apakah ini awal mula atau restart

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        if (isRestart)
        {
            // Jika ini dari tombol Play Again -> Langsung Main
            mainMenuPanel.SetActive(false);
            gameOverPanel.SetActive(false);
            Time.timeScale = 1f; // Waktu langsung berjalan
        }
        else
        {
            // Jika ini pertama kali aplikasi dibuka -> Tampilkan Menu
            mainMenuPanel.SetActive(true);
            gameOverPanel.SetActive(false);
            Time.timeScale = 0f; // Waktu dihentikan
        }

        ResetComboUI();
        
        // Spawn item awal
        for (int i = 0; i < 5; i++)
        {
            SpawnRandomItem();
        }
    }

    void Update()
    {
        if (isGameOver) return;

        // 1. Logika Timer Utama Game
        timeLeft -= Time.deltaTime;
        timerText.text = "Time: " + Mathf.CeilToInt(timeLeft).ToString();
        if (timeLeft <= 0) GameOver();

        // 2. Logika Countdown Combo Multiplier
        if (comboMultiplier > 1)
        {
            currentComboTime -= Time.deltaTime;
            
            // Update visual UI Bar
            comboBarFill.fillAmount = currentComboTime / maxCurrentComboTime;

            // Jika waktu kombo habis, reset multiplier ke 1
            if (currentComboTime <= 0)
            {
                ResetCombo();
            }
        }
    }

    public void AddScore(int points)
    {
        if (isGameOver) return;

        // Kalikan poin dengan multiplier saat ini
        score += (points * comboMultiplier);
        scoreText.text = "Score: " + score;

        // Tambah multiplier (Momentum)
        comboMultiplier++;
        
        // Rumus agar semakin tinggi kombo, semakin cepat waktunya habis (Minimal 0.5 detik)
        maxCurrentComboTime = Mathf.Max(0.5f, baseComboTime - (comboMultiplier * 0.15f));
        currentComboTime = maxCurrentComboTime;

        // Tampilkan UI Combo
        comboText.text = "x" + comboMultiplier;
        comboText.gameObject.SetActive(true);
        comboBarFill.transform.parent.gameObject.SetActive(true); // Memunculkan background dan bar

        // Spawn item baru setiap kali item diambil agar arena tidak pernah kosong
        SpawnRandomItem();
    }

    private void ResetCombo()
    {
        comboMultiplier = 1;
        ResetComboUI();
    }

    private void ResetComboUI()
    {
        comboText.gameObject.SetActive(false);
        comboBarFill.transform.parent.gameObject.SetActive(false);
    }

    private void SpawnRandomItem()
    {
        if (collectiblePrefabs.Length == 0) return;

        // Acak posisi X dan Z
        float randomX = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
        float randomZ = Random.Range(spawnAreaMin.y, spawnAreaMax.y);
        Vector3 randomPosition = new Vector3(randomX, 0.5f, randomZ); // Y=0.5 agar tidak tenggelam di lantai

        // Acak jenis item yang akan di-spawn
        int randomIndex = Random.Range(0, collectiblePrefabs.Length);

        // Spawn item ke arena
        Instantiate(collectiblePrefabs[randomIndex], randomPosition, Quaternion.identity);
    }

    void GameOver()
    {
        isGameOver = true;
        timeLeft = 0;
        timerText.text = "Time: 0";
        gameOverPanel.SetActive(true);
        ResetComboUI();

        int currentHighScore = PlayerPrefs.GetInt("HighScore", 0); 
        if (score > currentHighScore)
        {
            currentHighScore = score;
            PlayerPrefs.SetInt("HighScore", currentHighScore);
            PlayerPrefs.Save();
        }

        finalScoreText.text = "Final Score: " + score;
        highScoreText.text = "High Score: " + currentHighScore;
        Time.timeScale = 0f; 
    }

    // Fungsi untuk tombol Play Again
    public void RestartGame()
    {
        isRestart = true; // Beri tahu game bahwa ini adalah proses restart
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Fungsi untuk tombol Quit
    public void QuitGame()
    {
        Debug.Log("Game Exited!"); // Pesan ini hanya muncul di Editor
        Application.Quit(); // Ini akan menutup aplikasi saat dijalankan di HP Android
    }

    // Fungsi ini akan dipanggil oleh tombol PLAY
    public void StartGame()
    {
        mainMenuPanel.SetActive(false); // Sembunyikan menu
        Time.timeScale = 1f;            // Jalankan waktu dan pergerakan normal
    }
}