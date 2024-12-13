using System.Collections.Generic;
using UnityEngine;

public class PopSoundSfx : MonoBehaviour
{
    public AudioSource sfxSource;
    public List<AudioClip> popSound;


    [Header("Used Sound")]
    public List<AudioClip> usedSoundEffect;

    void Awake()
    {
        if (popSound != null && popSound.Count >= 3)
        {
            RandomizeAndUseSound();
        }
        else
        {
            Debug.LogWarning("popSound list has fewer than 3 sounds or is not set.");
        }
    }

    void RandomizeAndUseSound()
    {
        for (int i = 0; i < 3; i++)
        {
            int randomIndex = Random.Range(0, popSound.Count);

            AudioClip selectedSound = popSound[randomIndex];

            usedSoundEffect.Add(selectedSound);
        }
    }

    public void PlayRandomFromUsedSound()
    {
        if (usedSoundEffect != null && usedSoundEffect.Count > 0)
        {
            int randomIndex = Random.Range(0, usedSoundEffect.Count);
            AudioClip selectedClip = usedSoundEffect[randomIndex];
            sfxSource.PlayOneShot(selectedClip);
        }
        else
        {
            Debug.LogWarning("The usedSoundEffect list is empty or not set");
        }
    }
}
