using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using GooglePlayGames;
using GooglePlayGames.BasicApi;

public class LoadingScene : MonoBehaviour
{
    public Image loadingFill;

    public GameObject loading;
    public Button logInButton;

    [Header("Build Index: 2")]
    [SerializeField] private GameObject touchToStartUI;
    private bool isLoadingComplete = false;

    void Start()
    {
        Scene currentScene = SceneManager.GetActiveScene();

        if (currentScene.buildIndex == 0)
        {
            PlayGamesPlatform.Instance.Authenticate(status =>
            {
                if (status == SignInStatus.Success)
                {
                    loading.SetActive(true);
                    logInButton.gameObject.SetActive(false);
                    LoadScene(1);
                }
                else
                {
                    loading.SetActive(true);
                    logInButton.gameObject.SetActive(false);
                }
            });
        }
        else if (currentScene.buildIndex == 2)
        {
            if (touchToStartUI != null)
                touchToStartUI.SetActive(false);

            StartCoroutine(LoadSceneAsyncToGame(currentScene.buildIndex + 1));
        }
    }

    public void LoadScene(int sceneId)
    {
        StartCoroutine(LoadSceneAsync(sceneId));
    }

    IEnumerator LoadSceneAsync(int sceneId)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneId);

        while (!operation.isDone)
        {
            float progressValue = Mathf.Clamp01(operation.progress / 0.9f);

            loadingFill.fillAmount = progressValue;

            yield return null;
        }
    }

    IEnumerator LoadSceneAsyncToGame(int sceneId)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneId);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float progressValue = Mathf.Clamp01(operation.progress / 0.9f);
            loadingFill.fillAmount = progressValue;

            if (operation.progress >= 0.9f)
            {
                isLoadingComplete = true;

                if (touchToStartUI != null)
                    touchToStartUI.SetActive(true);

                break;
            }

            yield return null;
        }

        yield return new WaitUntil(() => isLoadingComplete && Input.touchCount > 0 || Input.GetMouseButtonDown(0));
        operation.allowSceneActivation = true;
    }
}
