using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadAsync : MonoBehaviour
{
    public Button levelbutton;
    public string nameScene;

    void Start()
    {
        levelbutton = GetComponent<Button>();
        levelbutton.onClick.AddListener(TaskOnClick);
    }

    void TaskOnClick()
    {
        SceneManager.LoadSceneAsync(nameScene);
    }
}
