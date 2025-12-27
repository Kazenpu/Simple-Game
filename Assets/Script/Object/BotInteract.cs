using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotInteract : MonoBehaviour
{
    public GameObject interactUI;
    void Start()
    {
        interactUI.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Loading Game");
            interactUI.SetActive(true);
        }
    }

    IEnumerator Interact()
    {
        yield return new WaitForSeconds(1f);
        
    }
}
