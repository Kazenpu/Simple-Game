using System.Collections;
using UnityEngine;

public class PlayerAttribute : MonoBehaviour
{
    [Header("Heart")]
    public int maxHeart = 5;
    public int baseHeart = 3;
    public int currentHeart { get; private set; }

    [Header("Damage")]
    public float damageCooldown = 1f;
    private bool canTakeDamage = true;
    private PlayerAnimation playerAnimation;
    private PlayerEvent playerEvent;

    
    [Header("Speed")]
    public float walkSpeed = 5f;
    public float runSpeed = 10f;

    [Header("Jump")]
    public int maxJumpCount = 2;
    public float jumpForce = 10f;

    public float CurrentSpeed { get; private set; }
    public bool CanRun { get; private set; }
    public int CurrentJumpCount { get; private set; }
    
    [Header("Water")]
    private float defaultWalkSpeed;
    private float defaultRunSpeed;
    private float defaultJumpForce;
    private bool isInWater;
    
    void Awake()
    {
        currentHeart = baseHeart;
        CurrentSpeed = walkSpeed;
        CurrentJumpCount = 0;
        
        defaultWalkSpeed = walkSpeed;
        defaultRunSpeed = runSpeed;
        defaultJumpForce = jumpForce;
        
        playerAnimation = GetComponentInChildren<PlayerAnimation>();
        playerEvent = GetComponent<PlayerEvent>();
    }

    void Start()
    {
        UIManager.Instance.UpdateHeart(currentHeart);
    }
    
    public void EnterWater()
    {
        if (isInWater) return;

        isInWater = true;

        walkSpeed = defaultWalkSpeed * 0.5f;
        runSpeed  = defaultRunSpeed  * 0.5f;
        jumpForce = defaultJumpForce * 0.5f;

        CurrentSpeed = CanRun ? runSpeed : walkSpeed;
    }

    public void ExitWater()
    {
        if (!isInWater) return;

        isInWater = false;

        walkSpeed = defaultWalkSpeed;
        runSpeed  = defaultRunSpeed;
        jumpForce = defaultJumpForce;

        CurrentSpeed = CanRun ? runSpeed : walkSpeed;
    }

    public void EnableRun()
    {
        CanRun = true;
        CurrentSpeed = runSpeed;
    }

    public void DisableRun()
    {
        CanRun = false;
        CurrentSpeed = walkSpeed;
    }

    public bool CanJump()
    {
        return CurrentJumpCount < maxJumpCount;
    }

    public void UseJump()
    {
        CurrentJumpCount++;
    }

    public void ResetJump()
    {
        CurrentJumpCount = 0;
    }

    public void TakeDamage(int dmg)
    {
        if (!canTakeDamage || currentHeart <= 0)
            return;

        currentHeart -= dmg;
        currentHeart = Mathf.Clamp(currentHeart, 0, maxHeart);

        playerEvent.JumpUp();
            
        UIManager.Instance.UpdateHeart(currentHeart);
        Debug.Log("Health: " + currentHeart);
        
        if (playerAnimation != null)
            playerAnimation.PlayHurt();

        if (currentHeart <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(DamageCooldown());
        }
    }
    
    private IEnumerator DamageCooldown()
    {
        canTakeDamage = false;
        yield return new WaitForSeconds(damageCooldown);
        canTakeDamage = true;
    }

    public void Heal(int amount)
    {
        currentHeart += amount;
        currentHeart = Mathf.Clamp(currentHeart, 0, maxHeart);

        UIManager.Instance.UpdateHeart(currentHeart);
        Debug.Log("Health: " + currentHeart);
    }

    void Die()
    {
        Debug.Log("Player Dead");

        if (playerAnimation != null)
            playerAnimation.PlayDead();
        
        UIManager.Instance.IsDead();
    }
}