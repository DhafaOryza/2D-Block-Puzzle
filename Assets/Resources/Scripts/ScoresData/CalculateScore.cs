using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class Score
{
    public int score;

    public Score(int score)
    {
        this.score = score;
    }
}

public class ScoreList
{
    public List<Score> scores = new List<Score>();
}

public class CalculateScore : MonoBehaviour
{
    public Text text;
    string filePath = $"Assets/Resources/Scripts/ScoresData/scores.json";
    private ScoreList scoreList;

    private void Start()
    {
        scoreList = new ScoreList();
        DisplayScores();
    }

    public void DisplayScores()
    {
        LoadScores();
        foreach (var score in scoreList.scores)
        {
            text.text = score.score.ToString();
        }
    }

    public void AddScore(int score)
    {
        if (!File.Exists(filePath))
        {
            scoreList = new ScoreList();
            Score newScore = new Score(score);
            scoreList.scores.Add(newScore);
            SaveData();
        }
        else
        {
            UpdateData(score);
        }
    }

    private void UpdateData(int newScore)
    {
        foreach (var score in scoreList.scores)
        {
            score.score = newScore;
            SaveData();
            return;
        }
    }

    public void DeleteData()
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
        else
        {
            Debug.LogWarning("You don't have any JSON file!");
        }
    }

    public void SaveData()
    {
        string json = JsonUtility.ToJson(scoreList, true);
        File.WriteAllText(filePath, json);
        Debug.Log("Scores saved to: " + filePath);
    }

    private void LoadScores()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            scoreList = JsonUtility.FromJson<ScoreList>(json);
            Debug.Log("Scores loaded from file");
        }
        else
        {
            Debug.Log("No save file found, creating new score list");
            scoreList = new ScoreList();
        }
    }
}
