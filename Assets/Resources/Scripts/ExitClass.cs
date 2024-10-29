using UnityEngine.SceneManagement;
using UnityEngine;

public class ExitClass : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(this);
    }

    void Update()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        if (currentScene.buildIndex == 1)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ExitApplication();
            }
        }
    }

    public void ExitApplication()
    {
        Application.Quit();
    }
}
