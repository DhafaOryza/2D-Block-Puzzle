using System.IO;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

[System.Serializable]
public class GridSize
{
    public int x;
    public int y;

    public GridSize(int x, int y)
    {
        this.x = x;
        this.y = y;
    }
}

[System.Serializable]
public class Level
{
    public int levelNumber;
    public bool isLocked;
    public GridSize gridSize;

    public Level(int levelNumber, bool isLocked, int gridX, int gridY)
    {
        this.levelNumber = levelNumber;
        this.isLocked = isLocked;
        this.gridSize = new GridSize(gridX, gridY);
    }
}

[System.Serializable]
public class LevelCollection
{
    public List<Level> levelCollection = new List<Level>();
}

public class LevelManager : MonoBehaviour
{
    private string filePath;
    public LevelCollection levelCollection;
    public SaveSystem saveSystem;

    private void Start()
    {
        filePath = $"Assets/Resources/Scripts/Level/levels.json";
        LoadLevels();

        Scene currentScene = SceneManager.GetActiveScene();
        if (currentScene.name == "Win_Window")
        {
            UnlockedNextLevel();
        }
    }

    // Create a new level or update if it already exists
    public void AddLevel(int levelNumber, bool isLocked, int gridX, int gridY)
    {
        // Check if the level already exists
        Level existingLevel = GetLevel(levelNumber);

        if (existingLevel != null)
        {
            // If the level exists, update it
            UpdateLevel(levelNumber, isLocked, gridX, gridY);
            Debug.Log($"Level {levelNumber} updated.");
        }
        else
        {
            if (levelCollection == null)
            {
                levelCollection = new LevelCollection();
            }
            // If the level doesn't exist, add a new one
            Level newLevel = new Level(levelNumber, isLocked, gridX, gridY);
            levelCollection.levelCollection.Add(newLevel);
            SaveLevels();
            Debug.Log($"Level {levelNumber} added.");
        }
    }

    // Read/Get a specific level by its number
    public Level GetLevel(int levelNumber)
    {
        return levelCollection.levelCollection.Find(level => level.levelNumber == levelNumber);
    }

    // Update a specific level's information
    public void UpdateLevel(int levelNumber, bool isLocked, int gridX, int gridY)
    {
        Level levelToUpdate = GetLevel(levelNumber);

        if (levelToUpdate != null)
        {
            levelToUpdate.isLocked = isLocked;
            levelToUpdate.gridSize.x = gridX;
            levelToUpdate.gridSize.y = gridY;
            SaveLevels();
        }
        else
        {
            Debug.LogError("Level not found!");
        }
    }

    // Delete a level by its number
    public void DeleteLevel(int levelNumber)
    {
        Level levelToDelete = GetLevel(levelNumber);

        if (levelToDelete != null)
        {
            levelCollection.levelCollection.Remove(levelToDelete);
            SaveLevels();
        }
        else
        {
            Debug.LogError("Level not found!");
        }
    }

    // Save levels to a JSON file
    private void SaveLevels()
    {
        string json = JsonUtility.ToJson(levelCollection, true);
        File.WriteAllText(filePath, json);
        Debug.Log("Levels saved to: " + filePath);
    }

    // Load levels from a JSON file
    private void LoadLevels()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            levelCollection = JsonUtility.FromJson<LevelCollection>(json);
            Debug.Log("Levels loaded from file.");
        }
        else
        {
            levelCollection = new LevelCollection();  // Initialize an empty collection if no file exists
            Debug.Log("No saved data found, initializing empty level collection.");
        }
    }

    // Get all levels
    public List<Level> GetAllLevels()
    {
        return levelCollection.levelCollection;
    }

    public void UnlockedNextLevel()
    {
        levelCollection.levelCollection[saveSystem.LoadLevelIndex() + 1].isLocked = false;
        SaveLevels();
    }
}
