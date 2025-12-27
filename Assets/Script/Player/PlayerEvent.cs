using System.ComponentModel.Design.Serialization;
using UnityEngine;

public class PlayerEvent : MonoBehaviour
{
    public bool IsGrounded { get; private set; }
    public bool IsInWater { get; private set; }

    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask waterLayer;
    
    private PlayerAttribute attribute;
    private Rigidbody2D rb;

    public float bouceForce = 4f;

    void Awake()
    {
        attribute = GetComponent<PlayerAttribute>();
        rb  = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        bool wasGrounded = IsGrounded;
        
        int index = new LayerMask();
        
        IsGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundRadius,
            groundLayer | waterLayer
        );

        if (!wasGrounded && IsGrounded)
        {
            attribute.ResetJump();
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsLayer(collision.gameObject.layer, waterLayer))
        {
            if (IsInWater) return;

            IsInWater = true;
            attribute.EnterWater();
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (IsLayer(collision.gameObject.layer, waterLayer))
        {
            IsInWater = false;
            attribute.ExitWater();
        }
    }
    
    bool IsLayer(int layer, LayerMask mask)
    {
        return (mask.value & (1 << layer)) != 0;
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        var item = other.GetComponent<IItem>();
        if (item != null)
        {
            item.OnPickup(this);
        }

        if (other.CompareTag("EnemyHitBox"))
        {
            JumpUp();
        }
    }
    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
    }

    public void JumpUp()
    {
        if (rb == null) return;
        
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, bouceForce);
    }
}