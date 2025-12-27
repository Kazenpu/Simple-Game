using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public int coin { get; private set; }
    public int chest { get; private set; }
    public bool HasKey { get; private set; }

    public void AddCoin(int amount = 1)
    {
        coin += amount;
        UIManager.Instance.UpdateCoin(coin);
    }

    public void AddKey()
    {
        HasKey = true;
        UIManager.Instance.UpdateKey(true);
    }

    public void UseKey()
    {
        HasKey = false;
        UIManager.Instance.UpdateKey(false);
    }

    public void AddChest()
    {
        chest++;
        UIManager.Instance.UpdateChest(chest);
    }
}