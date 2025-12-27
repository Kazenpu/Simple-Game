using UnityEngine;

public class Coin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        var inv = other.GetComponent<PlayerInventory>();
        if (inv == null) return;

        inv.AddCoin();
        AudioManager.Instance.CoinSound();
        Destroy(gameObject);
    }
}