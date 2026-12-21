using UnityEngine;
using System.Collections.Generic;

public class InfluenceMap : MonoBehaviour
{
    public static InfluenceMap Instance { get; private set; }

    [SerializeField] private int gridSize = 30;
    [SerializeField] private float cellSize = 2f;
    [SerializeField] private Vector3 gridOrigin;
    [SerializeField] private float decayRate = 0.85f;
    [SerializeField] private float propagationStrength = 0.6f;

    private readonly List<EnemyController> enemies = new List<EnemyController>();
    private float[,] playerInfluence;
    private float[,] enemyInfluence;
    private float[,] propagationBuffer;

    void Awake()
    {
        Instance = this;
        playerInfluence = new float[gridSize, gridSize];
        enemyInfluence = new float[gridSize, gridSize];
        propagationBuffer = new float[gridSize, gridSize];
    }

    void OnEnable()
    {
        EnemyController.OnEnemyDeath += UpdateEnemies;
    }

    void OnDisable()
    {
        EnemyController.OnEnemyDeath -= UpdateEnemies;
    }

    void Update()
    {
        Decay();

        if (GameManager.Instance?.PlayerTransform != null)
        {
            Stamp(playerInfluence, WorldToGrid(GameManager.Instance.PlayerTransform.position), 1f, 4);
        }

        foreach (var enemy in enemies)
        {
            Stamp(enemyInfluence, WorldToGrid(enemy.transform.position), 0.6f, 2);
        }

        Propagate(playerInfluence);
    }

    public void RegisterEnemy(EnemyController enemy) => enemies.Add(enemy);

    public Vector3 GetBestTacticalPosition(Vector3 enemyPos, float searchRadius = 10f)
    {
        Vector2Int center = WorldToGrid(enemyPos);
        int cells = Mathf.CeilToInt(searchRadius / cellSize);

        Vector2Int best = center;
        float bestScore = float.MinValue;

        for (int dx = -cells; dx <= cells; dx++)
        {
            for (int dz = -cells; dz <= cells; dz++)
            {
                int nx = center.x + dx, nz = center.y + dz;
                if (nx < 0 || nx >= gridSize || nz < 0 || nz >= gridSize) continue;

                float score = playerInfluence[nx, nz] - (enemyInfluence[nx, nz] * 2.5f);
                if (score > bestScore)
                {
                    bestScore = score;
                    best = new Vector2Int(nx, nz);
                }
            }
        }

        Vector3 bestWorld = GridToWorld(best);
        Vector2 jitter = UnityEngine.Random.insideUnitCircle * 1.5f;

        return bestWorld + new Vector3(jitter.x, 0f, jitter.y);
    }

    private void UpdateEnemies()
    {
        enemies.RemoveAll(enemy => enemy == null);
    }

    private void Decay()
    {
        for (int x = 0; x < gridSize; x++)
            for (int z = 0; z < gridSize; z++)
            {
                playerInfluence[x, z] *= decayRate;
                enemyInfluence[x, z] *= decayRate;
            }
    }

    private void Stamp(float[,] map, Vector2Int cell, float strength, int radius)
    {
        for (int dx = -radius; dx <= radius; dx++)
            for (int dz = -radius; dz <= radius; dz++)
            {
                int nx = cell.x + dx, nz = cell.y + dz;
                if (nx < 0 || nx >= gridSize || nz < 0 || nz >= gridSize) continue;

                float dist = Mathf.Sqrt(dx * dx + dz * dz);
                map[nx, nz] = Mathf.Max(map[nx, nz], strength * Mathf.Exp(-dist * 0.5f));
            }
    }

    private void Propagate(float[,] map)
    {
        System.Array.Copy(map, propagationBuffer, map.Length);
        
        for (int x = 1; x < gridSize - 1; x++)
        {
            for (int z = 1; z < gridSize - 1; z++)
            {
                map[x, z] = Mathf.Max(map[x, z], propagationStrength * Mathf.Max(
                    Mathf.Max(propagationBuffer[x - 1, z], propagationBuffer[x + 1, z]), 
                    Mathf.Max(propagationBuffer[x, z - 1], propagationBuffer[x, z + 1])));
            }
        }
    }

    private Vector2Int WorldToGrid(Vector3 worldPos)
    {
        int x = Mathf.Clamp(Mathf.FloorToInt((worldPos.x - gridOrigin.x) / cellSize), 0, gridSize - 1);
        int z = Mathf.Clamp(Mathf.FloorToInt((worldPos.z - gridOrigin.z) / cellSize), 0, gridSize - 1);
        return new Vector2Int(x, z);
    }

    private Vector3 GridToWorld(Vector2Int cell)
    {
        return gridOrigin + new Vector3(cell.x * cellSize + cellSize * 0.5f, 0f, cell.y * cellSize + cellSize * 0.5f);
    }
}