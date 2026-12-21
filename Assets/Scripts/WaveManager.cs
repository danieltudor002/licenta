using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class WaveManager : MonoBehaviour
{
    [Header("Wave Settings")]
    [SerializeField] private int totalWaves = 5;
    [SerializeField] private int baseEnemyCount = 4;
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private int timeBetweenWaves = 5;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Pickups")]
    [SerializeField] private GameObject healthPickupPrefab;
    [SerializeField] private Transform[] pickupSpawnPoints;
    [SerializeField] private int pickupsPerWave = 2;

    public event Action<int> OnWaveStarted;
    public event Action<int> OnWaveComplete;
    public event Action<int, int> OnWaveCountdown;
    public event Action OnAllWavesComplete;

    private int currentWaveIndex;
    private int activeEnemyCount;
    
    void OnEnable()
    {
        EnemyController.OnEnemyDeath += HandleEnemyDeath;
    }

    void OnDisable()
    {
        EnemyController.OnEnemyDeath -= HandleEnemyDeath;
    }

    void Start()
    {
        if (enemyPrefabs.Length > 0 && totalWaves > 0)
        {
            StartCoroutine(StartWave(0));
        }
    }

    private IEnumerator StartWave(int index)
    {
        yield return StartCoroutine(WaveCountdown(index + 1));

        currentWaveIndex = index;
        // PerformanceTracker.Instance?.ResetWaveStats();
        OnWaveStarted?.Invoke(index + 1);
        
        activeEnemyCount = 0;
        float diffMult = DifficultyManager.Instance != null ? DifficultyManager.Instance.WaveEnemyCountMultiplier : 2f;
        int enemiesToSpawn = Mathf.RoundToInt(baseEnemyCount * Mathf.Pow(diffMult, index));

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            GameObject randomPrefab = enemyPrefabs[UnityEngine.Random.Range(0, enemyPrefabs.Length)];
            SpawnEnemy(randomPrefab);
        }

        if (healthPickupPrefab != null && pickupSpawnPoints.Length > 0)
        {
            List<Transform> availablePoints = new List<Transform>(pickupSpawnPoints);

            int spawns = Mathf.Min(pickupsPerWave, availablePoints.Count);

            for (int i = 0; i < spawns; i++)
            {
                int randIndex = UnityEngine.Random.Range(0, availablePoints.Count);
                Transform sp = availablePoints[randIndex];
                
                Instantiate(healthPickupPrefab, sp.position, sp.rotation);
                availablePoints.RemoveAt(randIndex);
            }
        }

    }

    private void SpawnEnemy(GameObject enemyPrefab)
    {
        if (spawnPoints.Length == 0|| enemyPrefab == null) return;

        Transform spawnPoint = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];

        Vector2 randomSpread = UnityEngine.Random.insideUnitCircle * 10f;
        Vector3 spawnPos = spawnPoint.position + new Vector3(randomSpread.x, 0f, randomSpread.y);

        GameObject go = Instantiate(enemyPrefab, spawnPos, spawnPoint.rotation);
        if (InfluenceMap.Instance != null && go.TryGetComponent(out EnemyController enemy))
        {
            InfluenceMap.Instance.RegisterEnemy(enemy);
        }
        activeEnemyCount++;
    }

    private void HandleEnemyDeath()
    {
        activeEnemyCount--;

        if (activeEnemyCount <= 0)
        {
            activeEnemyCount = 0;
            Invoke(nameof(EndWave), 0.1f); 
        }
    }

    private void EndWave()
    {
        OnWaveComplete?.Invoke(currentWaveIndex + 1);

        Projectile[] projectiles = FindObjectsByType<Projectile>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (var p in projectiles)
        {
            Destroy(p.gameObject);
        }

        if (currentWaveIndex < totalWaves - 1)
        {
            StartCoroutine(StartWave(currentWaveIndex + 1));
        }
        else
        {
            OnAllWavesComplete?.Invoke();
        }
    }
    private IEnumerator WaveCountdown(int waveIndex)
    {
        for (int i = timeBetweenWaves; i > 0; i--)
        {
            OnWaveCountdown?.Invoke(waveIndex, i);
            yield return new WaitForSeconds(1f);
        }
    }
}