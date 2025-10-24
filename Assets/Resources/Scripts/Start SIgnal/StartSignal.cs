using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StartSignal : MonoBehaviour
{
    public static StartSignal Instance { get; set; }

    [SerializeField] private Animation _animation;
    [SerializeField] private Countdown _countdown;

    void Awake()
    {
        Instance = this;
    }

    public void Strating()
    {
        StartCoroutine(StartingCoroutine());
    }

    private IEnumerator StartingCoroutine()
    {
        _animation.Play();

        AnimationClip currentClip = _animation.clip;
        float duration = currentClip != null ? currentClip.length : 0f;

        yield return new WaitForSeconds(duration);

        _countdown.StartTimer();
        Destroy(gameObject);
    }
}
