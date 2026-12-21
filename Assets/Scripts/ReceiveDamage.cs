using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class ReceiveDamage : MonoBehaviour
{
    public int enemyHealth = 100;

    public bool Tank;
    public bool Fast;
    public bool Normal;

    public TextMeshProUGUI enemyHealthText;
    public Image healthBar;
    private NavMeshAgent agent;
    public int health = 3;
    public float atkPerSec = 1f;
    private float nextAtk = 0f;
    public Transform player;
    public Transform target;
    public GameControllerItems gameControllerItems;
    public SpawnEnemies waveManager;



    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        target = playerObj.transform;
        InvokeRepeating("UpdateTarget", 3f, 1f);
    }

    void Update()
    {
        if (player != null && health > 0)
        {
            agent.SetDestination(player.position);

            float distance = Vector3.Distance(transform.position, player.position);
            float atkRange = agent.stoppingDistance + 1f;

            if (distance <= atkRange && Time.time >= nextAtk)
            {
                nextAtk = Time.time + 3f / atkPerSec;
                
                Player Player = player.GetComponent<Player>();
                if (Player != null)
                {
                    Player.playerDamaged(1);
                   
                }
            }
        }
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("bullet"))
        {
            Destroy(collision.gameObject);
            if (Normal == true)
            {
                enemyHealth -= 10;
                enemyHealthText.text = enemyHealth.ToString();
                healthBar.fillAmount = enemyHealth / 100f;

                if (enemyHealth <= 0)
                {
                    if (waveManager != null)
                    {
                        waveManager.EnemyDied();
                    }
                    gameControllerItems.zombiesKilled();
                    Destroy(gameObject);
                }
            }

            if(Tank == true)
            {
                enemyHealth -= 10;
                enemyHealthText.text = enemyHealth.ToString();
                healthBar.fillAmount = enemyHealth / 200f;

                if (enemyHealth <= 0)
                {
                    if (waveManager != null)
                    {
                        waveManager.EnemyDied();
                    }
                    gameControllerItems.zombiesKilled();
                    Destroy(gameObject);
                }
            }

            if (Fast == true)
            {
                enemyHealth -= 10;
                enemyHealthText.text = enemyHealth.ToString();
                healthBar.fillAmount = enemyHealth / 50f;

                if (enemyHealth <= 0)
                {
                    if (waveManager != null)
                    {
                        waveManager.EnemyDied();
                    }
                    gameControllerItems.zombiesKilled();
                    Destroy(gameObject);
                }
            }
        }
    }
}