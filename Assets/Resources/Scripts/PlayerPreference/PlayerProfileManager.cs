using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class Player
{
    public string playerName;
    public int currency;
    public int highScore;

    public Player(int currency, int highScore)
    {
        this.currency = currency;
        this.highScore = highScore;
    }
}

public class PlayerProfileManager : MonoBehaviour
{
    private readonly string filePath = $"Assets/Resources/Scripts/PlayerPreference/Player.json";
    public Player profile;
    public Text namePlayerText;
    public Text currency;
    public Text highScore;
    public ScoreManager scoreManager;

    void Start()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        if (currentScene.name == "Menu_Window")
        {
            profile = LoadProfile();
            namePlayerText.text = profile.playerName;
            currency.text = profile.currency.ToString();
            highScore.text = profile.highScore.ToString();
        }
        // else if (currentScene.name == "Win_Window")
        // {
        //     StartCoroutine(UpdateProfileAfterDelay(0.5f));    
        // }
    }

    public IEnumerator UpdateProfileAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        UpdateProfile();
    }

    public Player CreateNewProfile()
    {
        Player newProfile = new Player(1000, 1000);
        SaveProfile(newProfile);
        return newProfile;
    }

    public void SaveProfile(Player profile)
    {
        string json = JsonUtility.ToJson(profile, true);

        File.WriteAllText(filePath, json);

        Debug.Log("Saved");
    }

    public Player LoadProfile()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);

            Player profile = JsonUtility.FromJson<Player>(json);
            Debug.Log("Loaded");

            return profile;
        }
        else
        {
            return null;
        }

    }

    public void UpdateProfile()
    {
        Player currentProfile = LoadProfile();

        int newScore = scoreManager.totalScores.currentScores;
        currentProfile.currency += newScore;

        if (newScore > currentProfile.highScore)
        {
            currentProfile.highScore = newScore;
        }

        string json = JsonUtility.ToJson(currentProfile, true);

        File.WriteAllText(filePath, json);
        Debug.Log("Updated");
    }

}
