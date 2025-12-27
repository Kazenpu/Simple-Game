using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Move")]
    public float speed = 2f;
    public float minRange = -1f;
    public float maxRange = 1f;

    [Header("Damage")]
    [SerializeField] private int damage = 1;

    private Vector2 startPos;
    private bool movingRight = true;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        startPos = transform.position;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        MoveHorizontal();
        FlipSprite();
    }

    void MoveHorizontal()
    {
        float targetX = movingRight
            ? startPos.x + maxRange
            : startPos.x + minRange;

        Vector2 targetPos = new Vector2(targetX, startPos.y);

        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPos,
            speed * Time.deltaTime
        );

        if (Mathf.Abs(transform.position.x - targetX) < 0.01f)
        {
            movingRight = !movingRight;
        }
    }

    void FlipSprite()
    {
        if (spriteRenderer == null) return;
        spriteRenderer.flipX = !movingRight;
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerAttribute player = other.GetComponent<PlayerAttribute>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerAttribute player = other.GetComponent<PlayerAttribute>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}