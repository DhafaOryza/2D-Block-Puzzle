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
    private readonly string filePath = $"Assets/Resources/Scripts/ScoresData/Scores.json";
    public TotalScores totalScores;
    public Text scoreText;

    void Start()
    {
        totalScores = LoadScore();
        Scene currentScene = SceneManager.GetActiveScene();
        if (currentScene.name == "Game_Window")
        {
            ResetScore();
        }
        else if (currentScene.name == "Win_Window")
        {
            scoreText.text = totalScores.currentScores.ToString();
        }
    }

    public void SaveTotalScore()
    {
        totalScores.currentScores = int.Parse(scoreText.text);
        SaveScore();
    }

    public void SaveScore()
    {
        string json = JsonUtility.ToJson(totalScores, true);

        File.WriteAllText(filePath, json);

        Debug.Log("Score saved");
    }

    public TotalScores LoadScore()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);

            TotalScores totalScores = JsonUtility.FromJson<TotalScores>(json);

            Debug.Log("Loaded");

            return totalScores;

        }
        else
        {
            SaveScore();
            return null;
        }
    }

    public void ResetScore()
    {
        totalScores.currentScores = 0;
        SaveScore();
    }

    public void MultiplyScore()
    {
        int multipleScore = totalScores.currentScores * 2;

        totalScores.currentScores = multipleScore;
        SaveScore();
    }
}
