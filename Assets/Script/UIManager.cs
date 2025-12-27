using System.Collections;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Text")]
    public TMP_Text coinText;
    public TMP_Text heartText;
    public TMP_Text chestText;

    [Header("Key Icon")]
    public GameObject keyIcon;
    
    [Header("Panel")]
    public GameObject losePanel;
    public GameObject levelPanel;

    void Awake()
    {
        Instance = this;
        levelPanel.SetActive(false);
        losePanel.SetActive(false);
    }

    void Start()
    {
        StartCoroutine("LevelPanel");
    }

    public void UpdateCoin(int value)
    {
        coinText.text = value.ToString();
    }

    public void UpdateHeart(int value)
    {
        heartText.text = value.ToString();
    }

    public void UpdateChest(int value)
    {
        chestText.text = value.ToString();
    }

    public void UpdateKey(bool hasKey)
    {
        keyIcon.SetActive(hasKey);
        if (!hasKey)
        {
            Debug.Log("Key Used");
        }
    }

    public void IsDead()
    {
        StartCoroutine("GameOver");
    }

    IEnumerator LevelPanel()
    {
        yield return new WaitForSeconds(0.5f);
        levelPanel.SetActive(true);
        
        yield return new WaitForSeconds(2f);
        levelPanel.SetActive(false);
    }

    IEnumerator GameOver()
    {
        yield return new WaitForSeconds(0.5f);
        losePanel.SetActive(true);
        Time.timeScale = 0;
    }
}