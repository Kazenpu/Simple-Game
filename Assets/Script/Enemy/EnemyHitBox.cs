using UnityEngine;

public class EnemyHitBox : MonoBehaviour
{
    private Animator animator;
    public GameObject enemy;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        
        animator.SetTrigger("Hurt");
        Destroy(enemy, 1f);
    }
}
