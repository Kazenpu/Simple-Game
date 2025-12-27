using UnityEngine;

public class MiniGame : MonoBehaviour
{
    [Header("Game Mode")]
    public GameObject platformHUD;
    public GameObject shootingHUD;

    void Start()
    {
        Time.timeScale = 1;
        
        platformHUD.SetActive(true);
        shootingHUD.SetActive(false);
    }

    public void OpenShootingGame()
    {
        platformHUD.SetActive(false);
        shootingHUD.SetActive(true);
    }

    public void CloseShootingGame()
    {
        platformHUD.SetActive(true);
        shootingHUD.SetActive(false);
    }
}
