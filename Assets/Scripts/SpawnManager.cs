using UnityEngine;
using TMPro;
using System.Collections;

public class SpawnManager : MonoBehaviour
{
    [Header("Configuración de Oleadas")]
    public GameObject enemyPrefab;            
    public Transform[] spawnPoints;           
    public float spawnInterval = 2.0f;        
    
    [Header("Parámetros por Oleada")]
    public int enemiesPerWave = 15;           
    public int totalWaves = 3;               
    private int currentWave = 1;
    private int enemiesSpawnedInCurrentWave = 0;
    private int enemiesAliveInScene = 0;

    [Header("Interfaz en las Paredes (Canvas Mundial)")]
    public TextMeshProUGUI[] waveTextDisplays; 

    [Header("Efectos de Sonido")]
    public AudioSource audioSource;
    public AudioClip waveCompletedClip;     
    public AudioClip goalClip;

    [Header("Marcador Global de Enemigos")]
    public TextMeshProUGUI globalEnemyCounterText; 
    private int totalEnemiesGame = 45;              
    private int totalEnemiesKilled = 0;                 

    void Start()
    {
        totalEnemiesGame = enemiesPerWave * totalWaves; 
        UpdateGlobalCounter();
        StartCoroutine(StartNextWaveRoutine());
    }

    IEnumerator StartNextWaveRoutine()
    {
        enemiesSpawnedInCurrentWave = 0;
        
        UpdateAllWaveTexts("Wave " + currentWave);

        // Ciclo de generación para la oleada actual
        while (enemiesSpawnedInCurrentWave < enemiesPerWave)
        {
            SpawnEnemy();
            enemiesSpawnedInCurrentWave++;
            enemiesAliveInScene++;

            yield return new WaitForSeconds(spawnInterval);
        }

        // Espera a que el jugador elimine al último enemigo de la oleada
        while (enemiesAliveInScene > 0)
        {
            yield return null; 
        }

        // Fin de la oleada actual
        currentWave++;

        if (currentWave <= totalWaves)
        {
            // Reproduce el sonido de oleada superada
            if (audioSource != null && waveCompletedClip != null)
            {
                audioSource.PlayOneShot(waveCompletedClip);
            }

            UpdateAllWaveTexts("Wave Completed! --Next Wave");
            yield return new WaitForSeconds(3f);
            StartCoroutine(StartNextWaveRoutine());
        }
        else
        {
            CompleteAllWaves();
        }
    }

    void SpawnEnemy()
    {
        if (spawnPoints.Length > 0 && enemyPrefab != null)
        {
            int randomIndex = Random.Range(0, spawnPoints.Length);
            Instantiate(enemyPrefab, spawnPoints[randomIndex].position, spawnPoints[randomIndex].rotation);
        }
    }

    public void NotifyEnemyDeath()
    {
        enemiesAliveInScene--;
        if (enemiesAliveInScene < 0) enemiesAliveInScene = 0;
        RegisterGlobalKill();
    }

    void RegisterGlobalKill()
    {
        if (totalEnemiesKilled < totalEnemiesGame)
        {
            totalEnemiesKilled++;
            UpdateGlobalCounter();
        }
    }

    void UpdateGlobalCounter()
    {
        if (globalEnemyCounterText != null)
        {
            globalEnemyCounterText.text = "Enemies: " + totalEnemiesKilled + " / " + totalEnemiesGame;
        }
    }

    void UpdateAllWaveTexts(string message)
    {
        foreach (var txt in waveTextDisplays)
        {
            if (txt != null)
            {
                txt.text = message;
            }
        }
    }

    void CompleteAllWaves()
    {
        if (audioSource != null && goalClip != null)
        {
            audioSource.PlayOneShot(goalClip);
        }

        UpdateAllWaveTexts("All Waves Completed!");
    }
}