using System.Collections;
using UnityEngine;

public class AnimationStartOnSceneLoad : MonoBehaviour
{
    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();

        animator.enabled = false;

        StartCoroutine(StartAnimationAfterSceneLoad());
    }

    private IEnumerator StartAnimationAfterSceneLoad()
    {
        yield return new WaitForEndOfFrame();

        animator.enabled = true;
    }
}
