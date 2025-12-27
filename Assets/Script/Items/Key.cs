using UnityEngine;

public class Key : MonoBehaviour
{
    public Vector3 followOffset = new Vector3(0, 1f, 0);

    private void OnTriggerEnter2D(Collider2D other)
    {
        var inv = other.GetComponent<PlayerInventory>();
        if (inv == null || inv.HasKey) return;

        inv.AddKey();
        AudioManager.Instance.KeySound();

        transform.SetParent(other.transform);
        transform.localPosition = followOffset;

        GetComponent<Collider2D>().enabled = false;
    }
}