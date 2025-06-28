using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingAnimation : MonoBehaviour
{
    public static LoadingAnimation Instance { get; set; }

    [SerializeField] private Animation _animation;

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

    public void StartLoadScene(int indexScene)
    {
        StartCoroutine(LoadSceneAnimation(indexScene));
    }

    private IEnumerator LoadSceneAnimation(int indexScene)
    {
        _animation.Play("Blank Animation Start");
        float duration = _animation.GetClip("Blank Animation Start").length;

        yield return new WaitForSeconds(duration);

        SceneManager.LoadScene(indexScene);
        _animation.Play("Blank Animation End");
        float endDuration = _animation.GetClip("Blank Animation End").length;

        yield return new WaitForSeconds(endDuration);

        Destroy(gameObject);
    }
}
