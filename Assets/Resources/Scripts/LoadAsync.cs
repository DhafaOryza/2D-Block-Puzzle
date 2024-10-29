using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadAsync : MonoBehaviour
{
    public void TaskOnClick(string nameScene)
    {
        SceneManager.LoadSceneAsync(nameScene);
    }
}
