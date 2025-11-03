using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Wave System")]
    public int currentWave = 1;
    public int enemiesPerWave = 5;
    public float waveMultiplier = 1.5f;
    public float timeBetweenWaves = 10f;
    private int enemiesAlive = 0;
    private bool waveInProgress = false;
    private float waveTimer = 0f;
    private bool isWaitingForNextWave = false;

    [Header("Spawning")]
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;

    [Header("Health Boxes")]
    public HealthBox[] healthBoxes;
    public int totalHealthBoxes = 5; // Total de cajas que aparecerán en el juego
    private int healthBoxesSpawned = 0;

    [Header("UI - TextMeshPro")]
    public TMP_Text waveText;
    public TMP_Text scoreText;
    public TMP_Text enemiesText;
    public TMP_Text waveTimerText;
    public TMP_Text victoryTimeText; // Texto en el panel de victoria
    public GameObject victoryPanel;
    public GameObject pausePanel;
    public GameObject gameOverPanel;

    [Header("Game Settings")]
    public int score = 0;
    public int maxWaves = 10;
    private bool isPaused = false;
    private bool gameWon = false;
    private bool gameOver = false;
    private float totalGameTime = 0f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        // Verificar referencias críticas
        if (enemyPrefab == null)
        {
            Debug.LogError("❌ FALTA ASIGNAR ENEMY PREFAB EN EL INSPECTOR!");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("❌ FALTA ASIGNAR SPAWN POINTS EN EL INSPECTOR!");
            return;
        }

        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (victoryPanel != null)
            victoryPanel.SetActive(false);
        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (healthBoxes != null)
        {
            foreach (HealthBox box in healthBoxes)
            {
                if (box != null)
                    box.gameObject.SetActive(false);
            }
        }

        UpdateUI();
        StartWave();
    }

    void Update()
    {
        if (gameOver || gameWon)
            return;

        // Cronómetro
        totalGameTime += Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        enemiesAlive = GameObject.FindGameObjectsWithTag("Enemy").Length;

        // PRIMERO: Verificar si todos los enemigos murieron
        if (waveInProgress && enemiesAlive <= 0 && !gameWon)
        {
            Debug.Log("✅ Wave " + currentWave + " completed!");
            waveInProgress = false;

            if (currentWave >= maxWaves)
            {
                Victory();
            }
            else
            {

                // Iniciar timer para siguiente oleada
                waveTimer = timeBetweenWaves;
                isWaitingForNextWave = true;
                Debug.Log("⏱️ Next wave in " + timeBetweenWaves + " seconds...");
            }
        }

        // DESPUÉS: Timer entre oleadas
        if (isWaitingForNextWave)
        {
            waveTimer -= Time.deltaTime;

            if (waveTimer <= 0)
            {
                Debug.Log("⏰ Timer finished! Starting next wave...");
                isWaitingForNextWave = false;
                NextWave();
            }
        }

        UpdateUI();
    }

    void StartWave()
    {
        waveInProgress = true;
        int enemiesToSpawn = Mathf.RoundToInt(enemiesPerWave * Mathf.Pow(waveMultiplier, currentWave - 1));

        Debug.Log("=== 🌊 WAVE " + currentWave + " STARTING ===");
        Debug.Log("📍 Spawning " + enemiesToSpawn + " enemies");

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null || spawnPoints.Length == 0)
        {
            Debug.LogError("❌ ERROR: No enemy prefab or spawn points set!");
            return;
        }

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        UnityEngine.AI.NavMeshHit hit;
        Vector3 finalPosition = spawnPoint.position;

        if (UnityEngine.AI.NavMesh.SamplePosition(spawnPoint.position, out hit, 5f, UnityEngine.AI.NavMesh.AllAreas))
        {
            finalPosition = hit.position;
        }
        else
        {
            Debug.LogWarning("⚠️ Spawn point not on NavMesh! Position: " + spawnPoint.position);
        }

        GameObject enemy = Instantiate(enemyPrefab, finalPosition, spawnPoint.rotation);
        Debug.Log("👹 ENEMY SPAWNED at " + finalPosition);

        if (!enemy.CompareTag("Enemy"))
        {
            enemy.tag = "Enemy";
            Debug.Log("🏷️ Tag 'Enemy' assigned");
        }
    }

   
    void NextWave()
    {
        currentWave++;
        Debug.Log("➡️ NEXT WAVE: Starting Wave " + currentWave);
        StartWave();
    }

    public void AddScore(int points)
    {
        score += points;
    }

    public void GameOver()
    {
        if (gameOver)
            return;

        gameOver = true;
        Time.timeScale = 0;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("💀 GAME OVER!");
    }

    void UpdateUI()
    {
        if (waveText != null)
            waveText.text = "Wave: " + currentWave + "/" + maxWaves;

        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (enemiesText != null)
            enemiesText.text = "Enemies: " + enemiesAlive;

        if (waveTimerText != null)
        {
            if (isWaitingForNextWave)
            {
                waveTimerText.text = "Next Wave in: " + Mathf.Ceil(waveTimer) + "s";
                waveTimerText.gameObject.SetActive(true);
            }
            else
            {
                waveTimerText.gameObject.SetActive(false);
            }
        }
    }

    void Victory()
    {
        gameWon = true;
        Time.timeScale = 0;

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);

            // Mostrar tiempo final
            if (victoryTimeText != null)
            {
                int minutes = Mathf.FloorToInt(totalGameTime / 60);
                int seconds = Mathf.FloorToInt(totalGameTime % 60);
                int milliseconds = Mathf.FloorToInt((totalGameTime * 100) % 100);
                victoryTimeText.text = string.Format("{0:00}:{1:00}:{2:00}", minutes, seconds, milliseconds);
            }
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("🏆 VICTORY! Time: " + totalGameTime.ToString("F2") + "s");
    }

    void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (pausePanel != null)
                pausePanel.SetActive(true);
        }
        else
        {
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            if (pausePanel != null)
                pausePanel.SetActive(false);
        }
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Time.timeScale = 1;
        Application.Quit();
        Debug.Log("Quit Game");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}