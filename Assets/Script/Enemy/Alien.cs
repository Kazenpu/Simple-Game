using UnityEngine;

public class Alien : MonoBehaviour
{
    [SerializeField] private int maxHealth = 2;
    private int currentHealth;

    void Awake()
    {
        AlienManager.Instance.RegisterAlien();
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        AlienManager.Instance.UnregisterAlien();
        Destroy(gameObject);
    }
}

