using UnityEngine;

public class SignPost : MonoBehaviour
{
    public GameObject chat;

    void Start()
    {
        chat.SetActive(false);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            chat.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        chat.SetActive(false);
    }
}
