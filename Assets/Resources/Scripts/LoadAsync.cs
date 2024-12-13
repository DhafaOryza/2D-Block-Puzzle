using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadAsync : MonoBehaviour
{
    public void TaskOnClick(int indexScene)
    {
        SceneManager.LoadSceneAsync(indexScene);
    }
}
