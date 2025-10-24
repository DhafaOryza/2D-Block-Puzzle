using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingScene : MonoBehaviour
{
    public static LoadingScene Instance { get; set; }

    public Image loadingFill;

    public GameObject loading;

    [Header("Build Index: 2")]
    [SerializeField] private GameObject touchToStartUI;
    [SerializeField] private Animation _animation;
    private bool isLoadingComplete = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    [System.Obsolete]
    void Start()
    {
        Scene currentScene = SceneManager.GetActiveScene();

        if (currentScene.buildIndex == 0)
        {
            loading.SetActive(true);
            LoadScene(1);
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

    [System.Obsolete]
    IEnumerator LoadSceneAsyncToGame(int sceneId)
    {
        if (Time.timeScale == 0f) Time.timeScale = 1f;

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneId);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float progressValue = Mathf.Clamp01(operation.progress / 0.9f);
            loadingFill.fillAmount = progressValue;

            if (operation.progress >= 0.9f)
            {
                isLoadingComplete = true;

                touchToStartUI?.SetActive(true);

                break;
            }

            yield return null;
        }

        if (isLoadingComplete)
        {
            yield return new WaitUntil(() => isLoadingComplete && Input.touchCount > 0 || Input.GetMouseButtonDown(0));
        }

        _animation.Play("Blank Animation Start");
        float duration = _animation.GetClip("Blank Animation Start").length;

        yield return new WaitForSeconds(duration);
        operation.allowSceneActivation = true;

        _animation.Play("Blank Animation End");

        float endDuration = _animation.GetClip("Blank Animation End").length;
        yield return new WaitForSeconds(endDuration);

        // Calling Start Signal
        FindObjectOfType<StartSignal>().Strating();

        Destroy(gameObject);
    }
}
