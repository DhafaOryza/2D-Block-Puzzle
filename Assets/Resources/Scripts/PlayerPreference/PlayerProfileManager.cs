using System;
using System.Collections;
using System.IO;
using GooglePlayGames;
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
    [Header("Build Index: 1")]
    public Player profile;
    public Text namePlayerText;
    [Header("Build Index: 4 || 5")]
    public ScoreManager scoreManager;

    void Start()
    {
        // Copy the default profile if it doesn't exist in persistentDataPath
        CopyDefaultProfile();

        profile = LoadProfile();
        profile.playerName = PlayGamesPlatform.Instance.GetUserDisplayName();
        SaveProfile(profile);

        namePlayerText.text = profile.playerName;
    }

    // This method checks if Player.json exists in persistentDataPath. If not, copy from StreamingAssets.
    private void CopyDefaultProfile()
    {
        string filePath = Path.Combine(Application.persistentDataPath, "Player.json");

        // Check if the file already exists in persistentDataPath
        if (!File.Exists(filePath))
        {
            // If not, copy from StreamingAssets
            string defaultFilePath = Path.Combine(Application.streamingAssetsPath, "Player.json");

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
        string filePath = Path.Combine(Application.persistentDataPath, "Player.json");

        if (profile != null)
        {
            string json = JsonUtility.ToJson(profile, true);
            File.WriteAllText(filePath, json);

        }
        else { }
    }

    public Player LoadProfile()
    {
        string filePath = Path.Combine(Application.persistentDataPath, "Player.json");

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            Player profile = JsonUtility.FromJson<Player>(json);

            return profile;
        }
        else
        {
            return null;
        }
    }

    public void UpdateProfile()
    {
        string filePath = Path.Combine(Application.persistentDataPath, "Player.json");

        Player currentProfile = LoadProfile();

        if (currentProfile != null)
        {
            int newScore = scoreManager.totalScores.currentScores;
            currentProfile.currency += newScore;

            if (newScore > currentProfile.highScore)
            {
                currentProfile.highScore = newScore;
            }

            string json = JsonUtility.ToJson(currentProfile, true);
            File.WriteAllText(filePath, json);
        }
        else { }
    }
}
