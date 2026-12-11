using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class ArenaSpawner : MonoBehaviour
{
    [SerializeField] private EnemyChaser enemyPrefab;
    [SerializeField] private CashPickup cashPrefab;
    [SerializeField, Min(1)] private int enemiesPerRun = 8;
    [SerializeField, Min(0.1f)] private float spawnInterval = 1f;
    [SerializeField, Min(0.1f)] private float enemySpeed = 2.3f;
    [SerializeField, Min(1)] private int enemyHealth = 3;
    [SerializeField, Min(0)] private int cashPerEnemy = 5;
    [SerializeField] private Vector2 spawnArea = new Vector2(8.5f, 4.8f);

    private readonly List<GameObject> activeEnemies = new List<GameObject>();
    private readonly List<GameObject> activePickups = new List<GameObject>();
    private readonly List<GameObject> activeProjectiles = new List<GameObject>();
    [SerializeField] private Transform player;
    [SerializeField] private ArenaLoop arenaLoop;
    private Coroutine spawnRoutine;
    private ArenaLevel level;

    public int EnemyTarget => level?.EnemyCount ?? enemiesPerRun;
    public event System.Action<EnemyChaser> BossSpawned;
    public EnemyChaser Boss { get; private set; }
    public void TrackProjectile(Projectile projectile)
    {
        activeProjectiles.RemoveAll(item => item == null);
        activeProjectiles.Add(projectile.gameObject);
    }

    public void ApplyLevel(ArenaLevel arenaLevel)
    {
        level = arenaLevel;
    }

    public void Configure(EnemyChaser enemy, CashPickup cash, Transform playerTransform, ArenaLoop loop)
    {
        enemyPrefab = enemy;
        cashPrefab = cash;
        player = playerTransform;
        arenaLoop = loop;
    }

    public void ResetSpawns()
    {
        if (spawnRoutine != null)
            StopCoroutine(spawnRoutine);
        spawnRoutine = null;

        for (int i = activeEnemies.Count - 1; i >= 0; i--)
            if (activeEnemies[i] != null) Destroy(activeEnemies[i]);
        for (int i = activePickups.Count - 1; i >= 0; i--)
            if (activePickups[i] != null) Destroy(activePickups[i]);
        for (int i = activeProjectiles.Count - 1; i >= 0; i--)
            if (activeProjectiles[i] != null) Destroy(activeProjectiles[i]);

        activeEnemies.Clear();
        activePickups.Clear();
        activeProjectiles.Clear();
        Boss = null;
    }

    public void BeginSpawning()
    {
        ResetSpawns();
        spawnRoutine = StartCoroutine(SpawnRoutine());
    }

    public void DropCash(Vector2 position, int amount)
    {
        if (cashPrefab == null || amount <= 0)
            return;

        CashPickup pickup = Instantiate(cashPrefab, position, Quaternion.identity);
        pickup.Initialize(arenaLoop, amount);
        activePickups.Add(pickup.gameObject);
    }

    private IEnumerator SpawnRoutine()
    {
        for (int i = 0; i < EnemyTarget && arenaLoop.IsRunning; i++)
        {
            SpawnEnemy(i);
            yield return new WaitForSeconds(level?.SpawnInterval ?? spawnInterval);
        }
        spawnRoutine = null;
    }

    private void SpawnEnemy(int spawnIndex)
    {
        Vector2 direction = Random.insideUnitCircle.normalized;
        if (direction.sqrMagnitude < 0.01f)
            direction = Vector2.right;
        Vector2 position = direction * Random.Range(4.5f, 6.5f);
        position.x = Mathf.Clamp(position.x, -spawnArea.x, spawnArea.x);
        position.y = Mathf.Clamp(position.y, -spawnArea.y, spawnArea.y);

        EnemyDefinition definition = level?.GetEnemy(spawnIndex);
        EnemyChaser enemy = Instantiate(definition != null && definition.Prefab != null ? definition.Prefab : enemyPrefab, position, Quaternion.identity);
        int health = Mathf.RoundToInt((level?.EnemyHealth ?? enemyHealth) * (definition != null ? definition.HealthMultiplier : 1f));
        enemy.GetComponent<Health>().Configure(health);
        enemy.Initialize(player, arenaLoop, this, level?.EnemySpeed ?? enemySpeed,
            (level?.CashPerEnemy ?? cashPerEnemy) * (definition != null && definition.Kind == EnemyKind.Boss ? 5 : 1), definition);
        activeEnemies.Add(enemy.gameObject);
        if (enemy.IsBoss)
        {
            Boss = enemy;
            BossSpawned?.Invoke(enemy);
        }
    }
}
