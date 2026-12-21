using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;
using System;

public class GameControllerItems : MonoBehaviour
{

    public int itemCollected;
    public int totalItems;
    public TMP_Text itemCountText;
    public TMP_Text enemyText;
    public int enemiesKilled;
    public GameObject Panel;
    public int kills;
    public TMP_Text Record;

    void Start()
    {
        totalItems = GameObject.FindGameObjectsWithTag("item").Length;
        kills = PlayerPrefs.GetInt("Record", 0);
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
        Record.text = "Kills record: " + kills;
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
        Panel.SetActive(true);
        Debug.Log("All items collected. Congrats!");
        Time.timeScale = 0f;
        if (enemiesKilled >= kills)
        {
            kills = enemiesKilled;
            PlayerPrefs.SetInt("Record", kills);
        }
        PlayerPrefs.Save();
    }
}