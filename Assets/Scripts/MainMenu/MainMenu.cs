using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI difficultyText;
    public TextMeshProUGUI difficultyDescription;
    public Button playButton;
    public Button easyButton;
    public Button normalButton;
    public Button hardButton;
    public Button extremeButton;
    public Button quitButton;
    
    [Header("Settings")]
    public string gameSceneName = "GameScene";
    
    private DifficultySettings currentDifficulty;

    void Start()
    {
        SetupUI();
        SetDifficulty(GameSettings.Normal); // Default to Normal
    }

    void SetupUI()
    {
        if (playButton) playButton.onClick.AddListener(StartGame);
        if (easyButton) easyButton.onClick.AddListener(() => SetDifficulty(GameSettings.Easy));
        if (normalButton) normalButton.onClick.AddListener(() => SetDifficulty(GameSettings.Normal));
        if (hardButton) hardButton.onClick.AddListener(() => SetDifficulty(GameSettings.Hard));
        if (extremeButton) extremeButton.onClick.AddListener(() => SetDifficulty(GameSettings.Extreme));
        if (quitButton) quitButton.onClick.AddListener(QuitGame);
        
        if (titleText) titleText.text = "ASTEROIDS";
    }

    void SetDifficulty(DifficultySettings difficulty)
    {
        currentDifficulty = difficulty;
        GameSettings.selectedDifficulty = difficulty;
        
        UpdateDifficultyDisplay();
    }

    void UpdateDifficultyDisplay()
    {
        if (difficultyText)
            difficultyText.text = $"Difficulty: {currentDifficulty.difficultyName}";
        
        if (difficultyDescription)
        {
            string description = GetDifficultyDescription(currentDifficulty);
            difficultyDescription.text = description;
        }
    }

    string GetDifficultyDescription(DifficultySettings difficulty)
    {
        switch (difficulty.difficultyName)
        {
            case "Easy":
                return "Relaxed gameplay\n• 5 Lives\n• Slow asteroids\n• Gentle spawning";
            case "Normal":
                return "Balanced challenge\n• 3 Lives\n• Normal speed\n• Standard spawning";
            case "Hard":
                return "Intense action\n• 2 Lives\n• Fast asteroids\n• Quick spawning";
            case "Extreme":
                return "Ultimate challenge\n• 1 Life\n• Very fast\n• Rapid spawning";
            default:
                return "Select a difficulty level";
        }
    }

    void StartGame()
    {
        Debug.Log($"Starting game with {currentDifficulty.difficultyName} difficulty");
        SceneManager.LoadScene(gameSceneName);
    }

    void QuitGame()
    {
        Debug.Log("Quitting game");
        Application.Quit();
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}