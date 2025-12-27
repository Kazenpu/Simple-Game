using UnityEngine;

public class Chest : MonoBehaviour
{
    private bool opened;
    public GameObject portal;

    void Start()
    {
        portal.SetActive(false);
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (opened) return;

        var inv = other.GetComponent<PlayerInventory>();
        if (inv == null || !inv.HasKey) return;

        opened = true;

        inv.UseKey();
        inv.AddChest();

        other.GetComponent<PlayerAnimation>()?.PlayPick();
        GetComponent<Animator>().SetTrigger("Opened");

        Portal();

        GetComponent<Collider2D>().enabled = false;
    }

    void Portal()
    {
        if (portal == null) return;
        portal.SetActive(true);
    }
}