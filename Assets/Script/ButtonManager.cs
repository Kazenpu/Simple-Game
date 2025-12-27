using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject menuPanel;
    public GameObject pausePanel;
    public GameObject settingPanel;
    public GameObject LevelPanel;

    private bool isPaused;

    void Start()
    {
        Time.timeScale = 1f;

        if (menuPanel != null) menuPanel.SetActive(true);
        if (pausePanel) pausePanel.SetActive(false);
        if (settingPanel) settingPanel.SetActive(false);
        if (LevelPanel) LevelPanel.SetActive(false);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    public void NextScene()
    {
        Time.timeScale = 1f;

        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            SceneManager.LoadScene("Menu");
        }
    }
    
    public void GoToLevel0()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Lv0_Tutorial");
    }

    public void GoToLevel1()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Lv1_Platform");
    }

    public void GoToLevel2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Lv2_Climb");
    }

    public void GoToLevel3()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Lv3_MiniGame");
    }

    public void Replay()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    
    public void TogglePause()
    {
        isPaused = !isPaused;
        pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void OpenSetting()
    {
        menuPanel.SetActive(false);
        settingPanel.SetActive(true);
    }

    public void CloseSetting()
    {
        settingPanel.SetActive(false);
        menuPanel.SetActive(true);
    }

    public void OpenLevel()
    {
        menuPanel.SetActive(false);
        LevelPanel.SetActive(true);
    }

    public void CloseLevel()
    {
        LevelPanel.SetActive(false);
        menuPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}