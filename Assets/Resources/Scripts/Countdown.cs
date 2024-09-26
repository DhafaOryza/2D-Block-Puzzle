using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Countdown : MonoBehaviour
{
    public Text text;
    public float timer;
    public string loseScene;
    public Text scoreText;
    public CalculateScore score;


    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            text.text = MathF.Floor(timer).ToString();

            if (timer <= 1)
            {
                int score = int.Parse(scoreText.text);
                FetchScoreData(score);
                SceneManager.LoadSceneAsync(loseScene);
            }
        }
        else
        {
            Debug.Log("You Lose");
        }
    }

    private void FetchScoreData(int newScore)
    {
        if (newScore > 0)
        {
            score.AddScore(newScore);
        }
    }
}
