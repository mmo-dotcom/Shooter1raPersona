using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public int playerHealth = 5;
    public int damage = 1;
    public GameObject panelLose;
    public GameObject panelDmg;
    public bool playerdamaged = false;

    void Start()
    {
        panelLose.SetActive(false);
        panelDmg.SetActive(false);
    }

    void Update()
    {
        
    }

    public void playerDamaged(int damaged)
    {
        playerHealth -= damage;
        playerdamaged = true;
        if (playerdamaged == true)
        {
            StartCoroutine(DmgEffect());
            if (playerHealth <= 0)
            {
                panelLose.gameObject.SetActive(true);
                Time.timeScale = 0f;
            }
        }
    }

    public IEnumerator DmgEffect()
    {
        Debug.Log("funcionoooo");
        panelDmg.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        panelDmg.SetActive(false);
    }
}
