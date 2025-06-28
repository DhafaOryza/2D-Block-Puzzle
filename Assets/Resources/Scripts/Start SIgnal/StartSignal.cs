using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StartSignal : MonoBehaviour
{
    [SerializeField] private Animation _animation;
    [SerializeField] private Countdown _countdown;
    [SerializeField] private List<Image> _images = new List<Image>();
    private int indexImage = 0;

    void Start()
    {
        StartCoroutine(Starting());
    }

    public void IncreaseIndexImage()
    {
        indexImage++;
    }

    private IEnumerator Starting()
    {
        _animation.Play();

        AnimationClip currentClip = _animation.clip;
        float duration = currentClip != null ? currentClip.length : 0f;

        yield return new WaitForSeconds(duration);

        _countdown.StartTimer();
        Destroy(gameObject);
    }
}
