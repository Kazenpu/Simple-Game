using UnityEngine;

public class Ground : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        var contact = collision.collider.GetComponent<IPlayerContact>();
        if (contact != null)
        {
            contact.OnPlayerEnter(collision);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        var contact = collision.collider.GetComponent<IPlayerContact>();
        if (contact != null)
        {
            contact.OnPlayerStay(collision);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        var contact = collision.collider.GetComponent<IPlayerContact>();
        if (contact != null)
        {
            contact.OnPlayerExit(collision);
        }
    }
}