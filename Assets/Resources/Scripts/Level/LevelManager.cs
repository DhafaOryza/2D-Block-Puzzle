using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
    public LevelCollection levelCollection;
    public SaveSystem saveSystem;
    private string filePath;
    public Text levelText;

    private void Start()
    {
        CopyDefaultProfile();

        // Set the file path to persistentDataPath
        filePath = Path.Combine(Application.persistentDataPath, "levels.json");

        LoadLevels();

        Scene currentScene = SceneManager.GetActiveScene();
        if (currentScene.name == "Game_Window")
        {
            levelText.text = levelCollection.levelCollection[saveSystem.LoadLevelIndex()].levelNumber.ToString();
        }
        else if (currentScene.name == "Win_Window" || currentScene.name == "Finish_Window")
        {
            UnlockNextLevel();
        }
    }

    private void CopyDefaultProfile()
    {
        string filePath = Path.Combine(Application.persistentDataPath, "levels.json");

        // Check if the file already exists in persistentDataPath
        if (!File.Exists(filePath))
        {
            // If not, copy from StreamingAssets
            string defaultFilePath = Path.Combine(Application.streamingAssetsPath, "levels.json");

            // On Android, you may need to use UnityWebRequest to access StreamingAssets
            string jsonData;

#if UNITY_ANDROID && !UNITY_EDITOR
            using (WWW www = new WWW(defaultFilePath))
            {
                while (!www.isDone) { }
                jsonData = www.text;
            }
#else
            jsonData = File.ReadAllText(defaultFilePath);
#endif

            // Write the copied file to persistentDataPath
            File.WriteAllText(filePath, jsonData);
            Debug.Log("Default profile copied to: " + filePath);
        }
    }

    // Create a new level or update it if it already exists
    public void AddLevel(int levelNumber, bool isLocked, int gridX, int gridY)
    {
        // Check if the level already exists
        Level existingLevel = GetLevel(levelNumber);

        if (existingLevel != null)
        {
            // Update the existing level
            UpdateLevel(levelNumber, isLocked, gridX, gridY);
            Debug.Log($"Level {levelNumber} updated.");
        }
        else
        {
            // If the level collection is null, initialize it
            if (levelCollection == null)
            {
                levelCollection = new LevelCollection();
            }

            // Add a new level
            Level newLevel = new Level(levelNumber, isLocked, gridX, gridY);
            levelCollection.levelCollection.Add(newLevel);
            SaveLevels();
            Debug.Log($"Level {levelNumber} added.");
        }
    }

    // Get a specific level by its number
    public Level GetLevel(int levelNumber)
    {
        return levelCollection?.levelCollection.Find(level => level.levelNumber == levelNumber);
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
            Debug.Log($"Level {levelNumber} updated.");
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
            Debug.Log($"Level {levelNumber} deleted.");
        }
        else
        {
            Debug.LogError("Level not found!");
        }
    }

    // Save levels to a JSON file
    private void SaveLevels()
    {
        if (levelCollection == null)
        {
            Debug.LogError("Level collection is null! Cannot save.");
            return;
        }

        // Convert the level collection to JSON format
        string json = JsonUtility.ToJson(levelCollection, true);

        // Write the JSON data to the file
        File.WriteAllText(filePath, json);
        Debug.Log("Levels saved to: " + filePath);
    }

    // Load levels from a JSON file
    private void LoadLevels()
    {
        if (File.Exists(filePath))
        {
            // Read the JSON data from the file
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
        return levelCollection?.levelCollection ?? new List<Level>();
    }

    // Unlock the next level after winning
    public void UnlockNextLevel()
    {
        int currentLevelIndex = saveSystem.LoadLevelIndex();

        if (currentLevelIndex + 1 < levelCollection.levelCollection.Count)
        {
            levelCollection.levelCollection[currentLevelIndex + 1].isLocked = false;
            SaveLevels();
            Debug.Log("Next level unlocked.");
        }
        else
        {
            Debug.LogWarning("No more levels to unlock.");
        }
    }
}
