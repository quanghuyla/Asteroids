using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    [Header("Prefabs")]
    public GameObject playerPrefab;
    public GameObject[] asteroidPrefabs;
    
    [Header("Spawn Settings")]
    public float spawnDistance = 8f;
    
    [Header("UI References")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI difficultyDisplayText;
    public TextMeshProUGUI gameOverText;
    public Button restartButton;
    public Button mainMenuButton;
    
    // [Header("Audio")]
    // public AudioClip explosionSound;
    // public AudioClip gameOverSound;
    
    // Game state (now using difficulty settings)
    private int currentScore = 0;
    private int currentLives;
    private bool gameOver = false;
    private GameObject currentPlayer;
    // private AudioSource audioSource;
    private bool isRespawning = false;
    
    // Timer system
    private float gameTime = 0f;
    private bool timerRunning = false;
    
    // Spawning system (from difficulty)
    private Coroutine asteroidSpawner;
    private float currentSpawnInterval;
    private DifficultySettings difficulty;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        LoadDifficultySettings();
        if (!ValidateSetup()) return;
        
        Initialize();
        StartGame();
    }

    void LoadDifficultySettings()
    {
        // Load selected difficulty or default to Normal
        difficulty = GameSettings.selectedDifficulty ?? GameSettings.Normal;
        Debug.Log($"Loaded difficulty: {difficulty.difficultyName}");
    }

    bool ValidateSetup()
    {
        if (playerPrefab == null || asteroidPrefabs.Length == 0 || 
            gameOverText == null || restartButton == null)
        {
            Debug.LogError("GameManager setup incomplete! Check prefab and UI assignments.");
            return false;
        }
        return true;
    }

    void Initialize()
    {
        // audioSource = GetComponent<AudioSource>();
        currentLives = difficulty.playerLives; // Use difficulty setting
        gameOver = isRespawning = false;
        gameTime = 0f;
        currentSpawnInterval = difficulty.asteroidSpawnInterval; // Use difficulty setting
        
        // Setup UI
        gameOverText.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
        if (mainMenuButton) mainMenuButton.gameObject.SetActive(false);
        
        restartButton.onClick.AddListener(RestartGame);
        if (mainMenuButton) mainMenuButton.onClick.AddListener(GoToMainMenu);
        
        // Display difficulty
        if (difficultyDisplayText)
            difficultyDisplayText.text = $"Difficulty: {difficulty.difficultyName}";
    }

    void StartGame()
    {
        ClearAllObjects();
        SpawnPlayer();
        SpawnInitialAsteroids();
        StartTimer();
        StartContinuousSpawning();
        UpdateUI();
    }

    void StartTimer()
    {
        timerRunning = true;
        gameTime = 0f;
    }

    void StopTimer()
    {
        timerRunning = false;
    }

    void StartContinuousSpawning()
    {
        if (asteroidSpawner != null) StopCoroutine(asteroidSpawner);
        asteroidSpawner = StartCoroutine(ContinuousAsteroidSpawning());
    }

    void StopContinuousSpawning()
    {
        if (asteroidSpawner != null) 
        {
            StopCoroutine(asteroidSpawner);
            asteroidSpawner = null;
        }
    }

    IEnumerator ContinuousAsteroidSpawning()
    {
        while (!gameOver)
        {
            yield return new WaitForSeconds(currentSpawnInterval);
            
            if (!gameOver)
            {
                int currentAsteroidCount = GameObject.FindGameObjectsWithTag("Asteroid").Length;
                
                if (currentAsteroidCount < difficulty.maxAsteroidsOnScreen) // Use difficulty setting
                {
                    SpawnSingleAsteroid();
                }
                
                // Use difficulty-based spawn rate increase
                currentSpawnInterval = Mathf.Max(0.5f, currentSpawnInterval - difficulty.spawnRateIncrease * Time.deltaTime);
            }
        }
    }

    void ClearAllObjects()
    {
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("Player")) Destroy(obj);
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("Asteroid")) Destroy(obj);
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("Bullet")) Destroy(obj);
    }

    void SpawnPlayer()
    {
        if (currentPlayer != null) Destroy(currentPlayer);
        if (playerPrefab == null || gameOver) return;
        
        currentPlayer = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity);
        
        var controller = currentPlayer.GetComponent<PlayerController>();
        var collider = currentPlayer.GetComponent<Collider2D>();
        var rb = currentPlayer.GetComponent<Rigidbody2D>();
        
        if (controller) controller.enabled = true;
        if (collider) { collider.enabled = true; collider.isTrigger = true; }
        if (rb) rb.gravityScale = 0;
    }

    void SpawnInitialAsteroids()
    {
        int initialCount = Mathf.Min(4, difficulty.maxAsteroidsOnScreen / 3);
        for (int i = 0; i < initialCount; i++)
        {
            SpawnSingleAsteroid();
        }
    }

    void SpawnSingleAsteroid()
    {
        Vector3 spawnPos = GetSafeSpawnPosition();
        GameObject prefab = asteroidPrefabs[Random.Range(0, asteroidPrefabs.Length)];
        GameObject asteroid = Instantiate(prefab, spawnPos, Quaternion.identity);
        
        // Apply difficulty-based speed to asteroid
        var asteroidController = asteroid.GetComponent<AsteroidController>();
        if (asteroidController)
        {
            asteroidController.minSpeed *= difficulty.asteroidSpeed;
            asteroidController.maxSpeed *= difficulty.asteroidSpeed;
        }
    }

    Vector3 GetSafeSpawnPosition()
    {
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector3 position = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * spawnDistance;
        return Vector3.Distance(position, Vector3.zero) < 3f ? position.normalized * 3f : position;
    }

    void Update()
    {
        if (timerRunning && !gameOver)
        {
            gameTime += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void AddScore(int points)
    {
        if (gameOver) return;
        currentScore += points;
        UpdateUI();
    }

    public void PlayerHit()
    {
        if (gameOver || isRespawning) return;
        
        // if (audioSource && explosionSound) audioSource.PlayOneShot(explosionSound);
        if (currentPlayer != null) { Destroy(currentPlayer); currentPlayer = null; }
        
        currentLives--;
        UpdateUI();
        
        if (currentLives <= 0)
            GameOver();
        else
            StartCoroutine(RespawnPlayer());
    }

    IEnumerator RespawnPlayer()
    {
        isRespawning = true;
        yield return new WaitForSeconds(2f);
        
        if (!gameOver) SpawnPlayer();
        isRespawning = false;
    }

    void GameOver()
    {
        gameOver = true;
        StopTimer();
        StopContinuousSpawning();
        
        if (currentPlayer?.GetComponent<PlayerController>()) 
            currentPlayer.GetComponent<PlayerController>().enabled = false;
        // if (audioSource && gameOverSound) audioSource.PlayOneShot(gameOverSound);
        
        gameOverText.gameObject.SetActive(true);
        gameOverText.text = $"GAME OVER\nDifficulty: {difficulty.difficultyName}\nFinal Score: {currentScore}\nTime Survived: {FormatTime(gameTime)}";
        restartButton.gameObject.SetActive(true);
        if (mainMenuButton) mainMenuButton.gameObject.SetActive(true);
    }

    void UpdateUI()
    {
        if (scoreText) scoreText.text = $"Score: {currentScore}";
        if (livesText) livesText.text = $"Lives: {currentLives}";
    }

    void UpdateTimerUI()
    {
        if (timerText) timerText.text = $"Time: {FormatTime(gameTime)}";
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public bool IsGameOver() => gameOver;
    public bool IsRespawning() => isRespawning;
    public float GetGameTime() => gameTime;
}