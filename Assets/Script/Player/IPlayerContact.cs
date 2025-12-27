using UnityEngine;

public interface IPlayerContact
{
    void OnPlayerEnter(Collision2D collision);
    void OnPlayerStay(Collision2D collision);
    void OnPlayerExit(Collision2D collision);
}
