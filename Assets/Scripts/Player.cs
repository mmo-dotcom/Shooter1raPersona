using StarterAssets;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public int playerHealth = 5;
    public int damage = 1;
    public GameObject panelLose;
    public GameObject panelDmg;
    public bool playerdamaged = false;
    public StarterAssetsInputs starterAssetsInputs;

    void Start()
    {
        panelLose.SetActive(false);
        panelDmg.SetActive(false);
        Time.timeScale = 1f;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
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
                gotomenu();
                Debug.Log("Funciono1");
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                starterAssetsInputs.cursorInputForLook = true;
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
    public IEnumerator gotomenu()
    {
        Debug.Log("Funciono2");
        SceneManager.LoadScene(0);
        yield return new WaitForSeconds(2f);
    }
}
