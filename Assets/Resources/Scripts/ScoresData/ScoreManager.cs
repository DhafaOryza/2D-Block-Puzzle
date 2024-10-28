using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class TotalScores
{
    public int currentScores;

    public TotalScores(int scores)
    {
        this.currentScores = scores;
    }
}

public class ScoreManager : MonoBehaviour
{
    public TotalScores totalScores;
    public Text scoreText;
    private string filePath;

    void Start()
    {
        CopyDefaultProfile();

        // Set the file path to persistentDataPath
        filePath = Path.Combine(Application.persistentDataPath, "scores.json");

        // Load scores at the start of the game
        totalScores = LoadScore();

        Scene currentScene = SceneManager.GetActiveScene();
        if (currentScene.name == "Game_Window")
        {
            ResetScore();
        }
        else if (currentScene.name == "Win_Window" || currentScene.name == "Finish_Window")
        {
            scoreText.text = totalScores.currentScores.ToString();
        }
    }

    private void CopyDefaultProfile()
    {
        string filePath = Path.Combine(Application.persistentDataPath, "scores.json");

        // Check if the file already exists in persistentDataPath
        if (!File.Exists(filePath))
        {
            // If not, copy from StreamingAssets
            string defaultFilePath = Path.Combine(Application.streamingAssetsPath, "scores.json");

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

    public void SaveTotalScore()
    {
        if (scoreText != null)
        {
            // Parse the score from the UI text and save it
            totalScores.currentScores = int.Parse(scoreText.text);
            SaveScore();
        }
    }

    // Save scores to the JSON file
    private void SaveScore()
    {
        // Convert the score to JSON format
        string json = JsonUtility.ToJson(totalScores, true);

        // Write the JSON data to the file
        File.WriteAllText(filePath, json);

        Debug.Log("Score saved to: " + filePath);
    }

    // Load scores from the JSON file
    private TotalScores LoadScore()
    {
        if (File.Exists(filePath))
        {
            // Read the JSON data from the file
            string json = File.ReadAllText(filePath);

            // Deserialize the JSON data into TotalScores object
            TotalScores loadedScores = JsonUtility.FromJson<TotalScores>(json);
            Debug.Log("Scores loaded from: " + filePath);
            return loadedScores;
        }
        else
        {
            // If no score file exists, initialize with 0 and save it
            TotalScores newScores = new TotalScores(0);
            SaveScore();  // Save the initial score
            Debug.Log("No score file found. Initialized and saved new score.");
            return newScores;
        }
    }

    // Reset the score to 0
    public void ResetScore()
    {
        totalScores.currentScores = 0;
        SaveScore();
        if (scoreText != null)
        {
            scoreText.text = totalScores.currentScores.ToString();
        }
        Debug.Log("Score reset to 0");
    }

    // Multiply the current score by 2
    public void MultiplyScore()
    {
        totalScores.currentScores *= 2;
        SaveScore();
        if (scoreText != null)
        {
            scoreText.text = totalScores.currentScores.ToString();
        }
        Debug.Log("Score multiplied");
    }
}
