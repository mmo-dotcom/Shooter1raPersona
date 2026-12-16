using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public int playerHealth = 5;
    public int damage = 1;
    public GameObject panelLose;

    void Start()
    {
        panelLose.SetActive(false);
    }

    void Update()
    {
        
    }

    public void playerDamaged(int damaged)
    {
        playerHealth -= damage;

        if (playerHealth <= 0)
        {
            panelLose.gameObject.SetActive(true);
            Time.timeScale = 0f;
        }
    }

}
