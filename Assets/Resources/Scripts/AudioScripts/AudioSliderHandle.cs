using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioSliderHandle : MonoBehaviour
{
    [Header("---Music components---")]
    public Slider musicSlider;
    public AudioSource audioSource;
    [Header("---SFX components---")]
    public Slider sfxSlider;
    public AudioSource sfxSource;
    public AudioSaveSystem audioSaveSystem;

    void Start()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        if (currentScene.name != "Finish_Window")
        {
            musicSlider.value = audioSaveSystem.audioSettings.music ? 1 : 0;
            sfxSlider.value = audioSaveSystem.audioSettings.sfx ? 1 : 0;

            musicSlider.onValueChanged.AddListener(delegate { OnMusicSliderChanged(); });
            sfxSlider.onValueChanged.AddListener(delegate { onSfxSliderChanged(); });
        }


    }

    void Update()
    {
        audioSource.mute = !audioSaveSystem.audioSettings.music;
        sfxSource.mute = !audioSaveSystem.audioSettings.sfx;
    }

    private void OnMusicSliderChanged()
    {
        audioSaveSystem.audioSettings.music = musicSlider.value == 1;
        audioSaveSystem.SaveSettings();
    }

    private void onSfxSliderChanged()
    {
        audioSaveSystem.audioSettings.sfx = sfxSlider.value == 1;
        audioSaveSystem.SaveSettings();
    }

}
