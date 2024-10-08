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
    private readonly string filePath = $"Assets/Resources/Scripts/AudioScripts/Settings.json";
    public AudioSettings audioSettings;

    void Awake()
    {
        audioSettings = LoadSettings();
    }

    public void SaveSettings()
    {
        string json = JsonUtility.ToJson(audioSettings, true);

        File.WriteAllText(filePath, json);

        Debug.Log("Settings Saved");
    }

    public AudioSettings LoadSettings()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);

            AudioSettings audioSettings = JsonUtility.FromJson<AudioSettings>(json);

            Debug.Log("Settings Loaded");
            return audioSettings;
        }
        else
        {
            return null;
        }
    }

}
