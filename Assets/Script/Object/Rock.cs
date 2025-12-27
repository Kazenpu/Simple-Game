using UnityEngine;

public class Rock : MonoBehaviour
{
    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerAnimation player = other.GetComponent<PlayerAnimation>();
        player.PLayPush();
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerAnimation player = other.GetComponent<PlayerAnimation>();
        player.ExitPush();
    }
}
