using UnityEngine;

public class Trap : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerAttribute player = other.GetComponent<PlayerAttribute>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
    
    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerAttribute player = other.GetComponent<PlayerAttribute>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}