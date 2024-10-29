using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("---Audio CLips---")]
    public AudioSource audioSource;
    public List<AudioClip> audioClips;
    [Header("---Sfx Clips---")]
    public AudioSource sfxSource;
    public List<AudioClip> sfxClips;
    private Queue<AudioClip> musicQueue = new Queue<AudioClip>();


    private void Start()
    {
        // Shuffle and queue the music
        SetupMusicQueue();

        // Start playing the first clip
        PlayNextClip();
    }

    private void Update()
    {
        if (!audioSource.isPlaying)
        {
            PlayNextClip();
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

    public void TouchButtonSfx()
    {
        sfxSource.PlayOneShot(sfxClips[0]);
    }

    public void CancelButtonSfx()
    {
        sfxSource.PlayOneShot(sfxClips[1]);
    }
}
