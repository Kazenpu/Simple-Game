using UnityEngine;

[RequireComponent(typeof(PlayerEvent))]
public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;

    private PlayerEvent playerEvent;
    private float lastMoveX = 1f;

    void Awake()
    {
        playerEvent = GetComponent<PlayerEvent>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }
    
    public void UpdateMove(float moveX)
    {
        Flip(moveX);
        Move(Mathf.Abs(moveX));
    }

    public void UpdateJump()
    {
        animator.SetTrigger("Jump");
        AudioManager.Instance.JumpSound();
    }

    void Update()
    {
        UpdateGround();
    }
    
    void Flip(float moveX)
    {
        if (moveX == 0) return;

        lastMoveX = moveX;
        spriteRenderer.flipX = moveX < 0;
    }

    void Move(float speedPercent)
    {
        if (animator == null) return;
        animator.SetFloat("Speed", speedPercent);
        
        if (speedPercent is > 0 and <= 1)
        {
            AudioManager.Instance.MoveSound();
        }
    }

    void UpdateGround()
    {
        if (animator == null) return;
        animator.SetBool("isGrounded", playerEvent.IsGrounded);
    }

    public void PlayPick()
    {
        if (animator == null) return;
        animator.SetTrigger("Pick");
        AudioManager.Instance.PickSound();
    }
    
    public void PlayHurt()
    {
        if (animator == null) return;
        animator.SetTrigger("Hurt");
        AudioManager.Instance.HurtSound();
    }

    public void PlayDead()
    {
        if (animator == null) return;
        animator.SetBool("isDead", true);
        
        AudioManager.Instance.Die();
    }

    public void PLayPush()
    {
        if (animator == null) return;
        animator.SetBool("isPushing", true);
    }
    
    public void ExitPush()
    {
        if (animator == null) return;
        animator.SetBool("isPushing", false);
    }
}