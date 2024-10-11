using System;
using System.IO;
using UnityEngine;

[Serializable]
public class AudioSettings
{
    public bool music;
    public bool sfx;

    public AudioSettings(bool music, bool sfx)
    {
        this.music = music;
        this.sfx = sfx;
    }
}

public class AudioSaveSystem : MonoBehaviour
{
    public AudioSettings audioSettings;
    private string filePath;

    void Awake()
    {
        CopyDefaultProfile();

        // Set the file path to persistent data path
        filePath = Path.Combine(Application.persistentDataPath, "Settings.json");

        // Load settings on Awake
        audioSettings = LoadSettings();

        // If no settings file exists, create default settings
        if (audioSettings == null)
        {
            audioSettings = new AudioSettings(true, true);  // Default settings: music and sfx enabled
            SaveSettings();  // Save default settings
        }
    }

    private void CopyDefaultProfile()
    {
        string filePath = Path.Combine(Application.persistentDataPath, "Settings.json");

        // Check if the file already exists in persistentDataPath
        if (!File.Exists(filePath))
        {
            // If not, copy from StreamingAssets
            string defaultFilePath = Path.Combine(Application.streamingAssetsPath, "Settings.json");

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

    public void SaveSettings()
    {
        // Convert the audio settings to JSON format
        string json = JsonUtility.ToJson(audioSettings, true);

        // Write the JSON data to the file
        File.WriteAllText(filePath, json);

        Debug.Log("Settings Saved: " + filePath);
    }

    public AudioSettings LoadSettings()
    {
        // Check if the settings file exists
        if (File.Exists(filePath))
        {
            // Read the JSON data from the file
            string json = File.ReadAllText(filePath);

            // Deserialize the JSON data into an AudioSettings object
            AudioSettings loadedSettings = JsonUtility.FromJson<AudioSettings>(json);

            Debug.Log("Settings Loaded from: " + filePath);
            return loadedSettings;
        }
        else
        {
            Debug.LogWarning("No settings file found. Loading defaults.");
            return null;  // Return null if no file exists (defaults will be used)
        }
    }
}
