using UnityEngine;

public class ShipAnimation : MonoBehaviour
{
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void UpdateMove(float moveX)
    {
        animator.SetBool("isLeft", moveX < -0.1f);
        animator.SetBool("isRight", moveX > 0.1f);
    }
}