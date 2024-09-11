using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Countdown : MonoBehaviour
{
    public Text text;
    public float timer;
    public string loseScene;


    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            text.text = MathF.Floor(timer).ToString();
            
            if (timer <= 1)
            {
                SceneManager.LoadSceneAsync(loseScene);
            }
        }
        else
        {
            Debug.Log("You Lose");
        }
    }
}
