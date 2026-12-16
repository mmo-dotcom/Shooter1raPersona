using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;
using System;

public class GameControllerItems : MonoBehaviour
{

    public int itemCollected;
    public int totalItems;
    public TextMeshProUGUI itemCountText;
    public TextMeshProUGUI enemyText;
    public int enemiesKilled;
    public GameObject Panel;

    void Start()
    {
        totalItems = GameObject.FindGameObjectsWithTag("item").Length;
        Panel.SetActive(false);
        UpdateUI();
    }

    public void zombiesKilled()
    {
        enemiesKilled++;
        UpdateUI();
    }

    private void UpdateUI()
    {
        itemCountText.text = "Items collected: " + itemCollected + "/" + totalItems;
        enemyText.text = "Zombies killed: " + enemiesKilled;
    }

    void Update()
    {
        UpdateUI();
    }

    public void CollectItem()
    {
        itemCollected++;
        Debug.Log("Item collected. Total items: " + itemCollected);
        UpdateUI();
        if (itemCollected >= totalItems)
        {
            winGame();
        }
    }

    public void winGame()
    {
        Debug.Log("All items collected. Congrats!");
        Panel.SetActive(true);
        Time.timeScale = 0f;
    }
}