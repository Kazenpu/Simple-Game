using UnityEngine;

public class Explosion : MonoBehaviour
{
    void Start()
    {
        AudioManager.Instance.ExplosionSound();
        Destroy(gameObject, 1f);
    }
}
