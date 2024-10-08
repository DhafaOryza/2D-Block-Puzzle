using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Countdown : MonoBehaviour
{
    public Text text;
    public float timer;
    public string winScene;
    public ScoreManager scoreManager;

    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            text.text = MathF.Floor(timer).ToString();

            if (timer < 1)
            {
                scoreManager.SaveTotalScore();
                SceneManager.LoadSceneAsync(winScene);
            }
        }
        else
        {
            Debug.Log("You Lose");
        }
    }

}
