using UnityEngine;

public class SmokeAnimation : MonoBehaviour
{
    private Animator animator;
    
    void Start()
    {
        animator = this.GetComponent<Animator>();
    }

    void Update()
    {
        CheckEndAnimation();
    }

    private void CheckEndAnimation()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f && !animator.IsInTransition(0))
        {
            DestroyItself();
        }
    }

    private void DestroyItself()
    {
        Destroy(this.gameObject);
    }
}
