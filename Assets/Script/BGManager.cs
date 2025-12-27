using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGManager : MonoBehaviour
{
    [Header("Background List")]
    public List<GameObject> backgrounds = new List<GameObject>();

    [Header("Move Settings")]
    public float moveSpeed = -1f;
    public float moveDuration = 2f;

    private int currentIndex = 0;
    private GameObject currentBG;
    private Vector3 startPosition;

    void Start()
    {
        if (backgrounds.Count == 0)
        {
            Debug.LogWarning("No background assigned!");
            return;
        }
        
        foreach (var bg in backgrounds)
            bg.SetActive(false);

        startPosition = new Vector3(0, -1.4f, 0);
        LoadBackground(currentIndex);
        StartCoroutine(BackgroundLoop());
    }

    void LoadBackground(int index)
    {
        if (currentBG != null)
            currentBG.SetActive(false);

        currentBG = backgrounds[index];
        currentBG.transform.position = startPosition;
        currentBG.SetActive(true);
    }

    IEnumerator BackgroundLoop()
    {
        while (true)
        {
            float timer = 0f;

            while (timer < moveDuration)
            {
                currentBG.transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
                timer += Time.deltaTime;
                yield return null;
            }
            
            currentIndex++;
            if (currentIndex >= backgrounds.Count)
                currentIndex = 0;

            LoadBackground(currentIndex);
        }
    }
}