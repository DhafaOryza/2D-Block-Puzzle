using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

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
    public bool unfinished;
    public bool finished;
    public GridSize gridSize;
    public int targetPoint;
    public int star;

    public Level(int levelNumber, bool isLocked, bool unfinished, bool finished, int gridX, int gridY, int targetPoint, int star)
    {
        this.levelNumber = levelNumber;
        this.isLocked = isLocked;
        this.unfinished = unfinished;
        this.finished = finished;
        this.gridSize = new GridSize(gridX, gridY);
        this.targetPoint = targetPoint;
        this.star = star;
    }
}

[System.Serializable]
public class LevelCollection
{
    public List<Level> Campground = new List<Level>();
    public List<Level> Beach = new List<Level>();
    public List<Level> Farm = new List<Level>();
}

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; set; }

    [Header("Build Index: 1")]
    public LevelCollection levelCollection;
    private string filePath;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        CopyDefaultProfile();

        // Set the file path to persistentDataPath
        filePath = Path.Combine(Application.persistentDataPath, "levels.json");

        LoadLevels();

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
        }
    }

    // Create a new level or update it if it already exists
    public void AddLevel(int indexCollection, int levelNumber, bool isLocked, bool unfinished, bool finished, int gridX, int gridY, int targetPoint, int star)
    {
        // Check if the level already exists
        Level existingLevel = GetLevel(indexCollection, levelNumber);

        if (existingLevel != null)
        {
            // Update the existing level
            UpdateLevel(indexCollection, levelNumber, isLocked, gridX, gridY);
        }
        else
        {
            // If the level collection is null, initialize it
            if (levelCollection == null)
            {
                levelCollection = new LevelCollection();
            }

            // Determine the correct list based on indexCollection
            List<Level> targetList = GetLevelListByIndex(indexCollection);

            if (targetList != null)
            {
                // Add a new level
                Level newLevel = new Level(levelNumber, isLocked, unfinished, finished, gridX, gridY, targetPoint, star);
                targetList.Add(newLevel);
                SaveLevels();
            }
            else
            {
                Debug.LogError("Invalid indexCollection: " + indexCollection);
            }
        }
    }

    // Get a specific level by its number
    public Level GetLevel(int indexCollection, int levelNumber)
    {
        List<Level> targetList = GetLevelListByIndex(indexCollection);

        if (targetList == null)
        {
            Debug.LogError($"Invalid indexCollection: {indexCollection}");
            return null;
        }

        return targetList.Find(level => level.levelNumber == levelNumber);
    }

    // Update a specific level's information
    public void UpdateLevel(int indexCollection, int levelNumber, bool isLocked, int gridX, int gridY)
    {
        Level levelToUpdate = GetLevel(indexCollection, levelNumber);

        if (levelToUpdate != null)
        {
            levelToUpdate.isLocked = isLocked;
            levelToUpdate.gridSize.x = gridX;
            levelToUpdate.gridSize.y = gridY;
            SaveLevels();
        }
        else { }
    }

    // Delete a level by its number
    public void DeleteLevel(int indexCollection, int levelNumber)
    {
        Level levelToDelete = GetLevel(indexCollection, levelNumber);

        List<Level> targetList = GetLevelListByIndex(indexCollection);

        if (targetList == null)
        {
            Debug.LogError($"Invalid indexCollection: {indexCollection}");
        }

        if (levelToDelete != null)
        {
            targetList.Remove(levelToDelete);
            SaveLevels();
        }
        else { }
    }

    // reset all data
    public void ResetAllLevelData()
    {
        File.Delete(filePath);

        CopyDefaultProfile();
    }

    // Save levels to a JSON file
    public void SaveLevels()
    {
        if (levelCollection == null)
        {
            return;
        }

        // Convert the level collection to JSON format
        string json = JsonUtility.ToJson(levelCollection, true);

        // Write the JSON data to the file
        File.WriteAllText(filePath, json);
    }

    // Load levels from a JSON file
    private void LoadLevels()
    {
        if (File.Exists(filePath))
        {
            // Read the JSON data from the file
            string json = File.ReadAllText(filePath);
            levelCollection = JsonUtility.FromJson<LevelCollection>(json);
        }
        else
        {
            levelCollection = new LevelCollection();  // Initialize an empty collection if no file exists
        }
    }

    // Get all levels
    public List<Level> GetAllLevels()
    {
        if (levelCollection == null)
            return new List<Level>();

        return levelCollection.GetType()
                              .GetProperties()
                              .Where(prop => prop.PropertyType == typeof(List<Level>))
                              .SelectMany(prop => (List<Level>)prop.GetValue(levelCollection))
                              .ToList();
    }

    public List<Level> GetLevelListByIndex(int index)
    {
        return index switch
        {
            0 => levelCollection.Campground,
            1 => levelCollection.Beach,
            2 => levelCollection.Farm,
            _ => null,
        };
    }
}
