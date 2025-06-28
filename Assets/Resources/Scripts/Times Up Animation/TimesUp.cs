using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TimesUp : MonoBehaviour
{
    [SerializeField] private Animation _animation;

    void Start()
    {
        StartCoroutine(DeleteAfterAnimation());
    }

    private IEnumerator DeleteAfterAnimation()
    {
        AnimationClip currentClip = _animation.clip;
        float duration = currentClip != null ? currentClip.length : 0f;

        yield return new WaitForSeconds(duration);

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        LoadingAnimation.Instance.StartLoadScene(nextSceneIndex);
        Destroy(gameObject);
    }
}
