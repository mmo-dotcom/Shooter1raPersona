using System.Collections;
using TMPro;
using UnityEngine;

public class SpawnEnemies: MonoBehaviour
{

    public Transform[] spawnPoints;        // Puntos de spawn en el mapa

    public GameObject normalEnemyPrefab;   // Enemigo normal (60% de probabilidad)
    public GameObject tankEnemyPrefab;      // Enemigo grande (20% de probabilidad)
    public GameObject fastEnemyPrefab;    // Enemigo tóxico (20% de probabilidad)

    public int currentRound = 0;           // Ronda actual
    public int totalRounds = 5;               // Total de rondas

    public int enemiesLeft;                // Enemigos que quedan vivos en la ronda
    private int enemiesToSpawn;            // Cuántos enemigos se crearán en esta ronda
    private int enemiesSpawnedSoFar;       // Cuántos se han creado ya
    private float spawnInterval = 2.0f;    // Tiempo entre el spawn de cada enemigo
    private bool isSpawning = false;

    void Start()
    {
        NextRound();
    }

    void Update()
    {
        // Si no está spawneando y ya no quedan enemigos, empieza la siguiente ronda
        if (!isSpawning && enemiesLeft <= 0)
        {
            if (totalRounds == 0 || currentRound < totalRounds)
            {
                NextRound();
            }
        }
    }

    void NextRound()
    {
        currentRound++;

        // Cada ronda hay más enemigos que la anterior
        enemiesToSpawn = Mathf.RoundToInt(currentRound * 3.5f + 5);
        if (enemiesToSpawn > 40)
        {
            enemiesToSpawn = 40;
        }
        enemiesLeft = enemiesToSpawn;
        enemiesSpawnedSoFar = 0;

        Debug.Log("Iniciando Ronda: " + currentRound + " | Enemigos totales: " + enemiesToSpawn);

        StartCoroutine(SpawnWave());
    }

    public IEnumerator SpawnWave()
    {
        isSpawning = true;

        while (enemiesSpawnedSoFar < enemiesToSpawn)
        {
            SpawnEnemy();
            enemiesSpawnedSoFar++;
            // Espera unos segundos antes de spawnear al siguiente
            yield return new WaitForSeconds(spawnInterval);
        }

        isSpawning = false;
    }

    void SpawnEnemy()
    {
        // Elige un punto de spawn aleatorio de la lista
        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform spawnPoint = spawnPoints[randomIndex];

        // 2. Sistema de probabilidad (Porcentaje de 0 a 100)
        float randomChance = Random.Range(0f, 100f);
        GameObject prefabToSpawn;

        if (randomChance <= 60f)
        {
            prefabToSpawn = normalEnemyPrefab; // 60% de probabilidad (de 0 a 60)
        }
        else if (randomChance > 60f && randomChance <= 80f)
        {
            prefabToSpawn = fastEnemyPrefab;    // 20% de probabilidad (de 60.01 a 80)
        }
        else
        {
            prefabToSpawn = tankEnemyPrefab;  // 20% de probabilidad (de 80.01 a 100)
        }

        GameObject newEnemy = Instantiate(prefabToSpawn, spawnPoint.position, spawnPoint.rotation);
        newEnemy.GetComponent<ReceiveDamage>().waveManager = this;

    }

    public void EnemyDied()
    {
        enemiesLeft--;
    }

}