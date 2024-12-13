using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
    [Header("Build Index: 3")]
    public SaveSystem saveSystem;
    [Header("Build Index: finish Scene")]
    public FinishWindowManager finishWindowManager;

    void Start()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        if (currentScene.buildIndex == 4)
        {
            finishWindowManager.UnlockNextLevel();
        }
    }
}
