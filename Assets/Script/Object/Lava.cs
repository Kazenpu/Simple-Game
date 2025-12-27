using UnityEngine;
using System.Collections;

public class Lava : MonoBehaviour
{
    [Header("Damage")]
    [SerializeField] private int damage = 1;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float delayBeforeMove = 1.5f;

    private bool canMove = false;

    private void Start()
    {
        StartCoroutine(StartLava());
    }

    private IEnumerator StartLava()
    {
        yield return new WaitForSeconds(delayBeforeMove);

        canMove = true;
    }

    private void Update()
    {
        if (!canMove) return;

        transform.Translate(Vector2.up * moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerAttribute player = other.GetComponent<PlayerAttribute>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerAttribute player = other.GetComponent<PlayerAttribute>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}