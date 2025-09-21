using UnityEngine;

[System.Serializable]
public class DifficultySettings
{
    public string difficultyName;
    public float asteroidSpawnInterval;
    public int maxAsteroidsOnScreen;
    public float spawnRateIncrease;
    public int playerLives;
    public float asteroidSpeed;

    public DifficultySettings(string name, float spawnInterval, int maxAsteroids, float rateIncrease, int lives, float speed)
    {
        difficultyName = name;
        asteroidSpawnInterval = spawnInterval;
        maxAsteroidsOnScreen = maxAsteroids;
        spawnRateIncrease = rateIncrease;
        playerLives = lives;
        asteroidSpeed = speed;
    }
}

public static class GameSettings
{
    public static DifficultySettings selectedDifficulty;
    
    public static DifficultySettings Easy = new DifficultySettings("Easy", 4f, 8, 0.05f, 5, 1f);
    public static DifficultySettings Normal = new DifficultySettings("Normal", 3f, 12, 0.1f, 3, 1.5f);
    public static DifficultySettings Hard = new DifficultySettings("Hard", 2f, 16, 0.15f, 2, 2f);
    public static DifficultySettings Extreme = new DifficultySettings("Extreme", 1.5f, 20, 0.2f, 1, 2.5f);
    
    static GameSettings()
    {
        selectedDifficulty = Normal;
    }
}