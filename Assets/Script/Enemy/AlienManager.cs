using UnityEngine;

public class AlienManager : MonoBehaviour
{
    public static AlienManager Instance;
    public GameObject portal;
    
    private int aliveCount = 0;

    void Awake()
    {
        Instance = this;
    }

    public void RegisterAlien()
    {
        aliveCount++;
    }

    public void UnregisterAlien()
    {
        aliveCount--;

        if (aliveCount <= 0)
        {
            OnAllAliensDead();
        }
    }

    void OnAllAliensDead()
    {
        Debug.Log("Alien = 0");
        portal.SetActive(true);
    }
}