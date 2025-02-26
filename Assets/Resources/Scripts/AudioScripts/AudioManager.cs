using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class Theme
{
    public List<AudioClip> forest;
    public List<AudioClip> beach;
    public List<AudioClip> farm;
}

public class AudioManager : MonoBehaviour
{
    public AudioSource audioSource;

    [Header("---Theme---")]
    public Theme theme;

    [Header("---Audio CLips---")]
    public List<AudioClip> audioClips;

    [Header("---Sfx Clips---")]
    public AudioSource sfxSource;
    public List<AudioClip> sfxClips;

    private Queue<AudioClip> musicQueue = new Queue<AudioClip>();

    Scene currentScene;

    private void Start()
    {
        currentScene = SceneManager.GetActiveScene();

        if (currentScene.buildIndex == 1)
        {
            // Subscribe to level index change event
            IndexLevelCollection.OnLevelIndexChanged += UpdateThemeMusic;

            // Play initial theme music based on level index
            UpdateThemeMusic(IndexLevelCollection.Instance.levelIndexCollection);

        }
        else
        {
            // Shuffle and queue the music
            SetupMusicQueue();

            // Start playing the first clip
            PlayNextClip();
        }

    }

    private void OnDestroy()
    {
        // Unsubscribe from the level index change event to avoid memory leaks
        if (currentScene.buildIndex == 1)
        {
            IndexLevelCollection.OnLevelIndexChanged -= UpdateThemeMusic;
        }
    }

    private void Update()
    {
        if (currentScene.buildIndex == 1)
        {
            if (!audioSource.isPlaying)
            {
                // Restart theme music if it finishes
                UpdateThemeMusic(IndexLevelCollection.Instance.levelIndexCollection);
            }
        }
        else
        {
            if (!audioSource.isPlaying)
            {
                PlayNextClip();
            }
        }
    }

    private void SetupMusicQueue()
    {
        // Randomize the first clip
        int randomIndex = Random.Range(0, audioClips.Count);
        AudioClip fisrtClip = audioClips[randomIndex];
        audioClips.RemoveAt(randomIndex);

        // Shuffle the rest of the clips and enqueue them
        List<AudioClip> shuffledClips = new List<AudioClip>(audioClips);
        ShuffleList(shuffledClips);
        musicQueue.Enqueue(fisrtClip);
        foreach (AudioClip clip in shuffledClips)
        {
            musicQueue.Enqueue(clip);
        }
    }

    private void PlayNextClip()
    {
        if (musicQueue.Count == 0)
        {
            // if the queue is empty, refill it with the shuffled audio clips
            RefillMusicQueue();
        }

        if (musicQueue.Count > 0)
        {
            audioSource.clip = musicQueue.Dequeue();
            audioSource.Play();
        }
    }

    private void RefillMusicQueue()
    {
        List<AudioClip> shuffledClip = new List<AudioClip>(audioClips);
        ShuffleList(shuffledClip);
        foreach (AudioClip clip in shuffledClip)
        {
            musicQueue.Enqueue(clip);
        }
    }

    private void ShuffleList(List<AudioClip> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            AudioClip temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    private void UpdateThemeMusic(int levelIndex)
    {
        switch (levelIndex)
        {
            case 0:
                PlayRandomClip(theme.beach);
                break;
            case 1:
                PlayRandomClip(theme.forest);
                break;
            case 2:
                PlayRandomClip(theme.farm);
                break;
            default:
                Debug.LogError("Theme not found for level index: " + levelIndex);
                break;
        }
    }

    private void PlayRandomClip(List<AudioClip> clipList)
    {
        if (clipList.Count == 0)
        {
            Debug.LogError("No audio clips available for the current theme.");
            return;
        }

        int randomIndex = Random.Range(0, clipList.Count);
        audioSource.clip = clipList[randomIndex];
        audioSource.Play();
    }

    public void TouchButtonSfx()
    {
        sfxSource.PlayOneShot(sfxClips[0]);
    }

    public void CancelButtonSfx()
    {
        sfxSource.PlayOneShot(sfxClips[1]);
    }
}
