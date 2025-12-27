using UnityEngine;

public class Heart : MonoBehaviour
{
    public int healAmount = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        var attr = other.GetComponent<PlayerAttribute>();
        if (attr == null) return;

        attr.Heal(healAmount);
        AudioManager.Instance.HeartSound();
        
        Destroy(gameObject);
    }
}