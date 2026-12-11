using System;
using UnityEngine;

[CreateAssetMenu(menuName = "House of Overkill/Arena Campaign")]
public sealed class ArenaCampaign : ScriptableObject
{
    [SerializeField] private ArenaLevel[] levels = Array.Empty<ArenaLevel>();
    [SerializeField] private string casinoScenePath;

    public int LevelCount => levels.Length;
    public string CasinoScenePath => casinoScenePath;

    public ArenaLevel GetLevel(int index)
    {
        return index >= 0 && index < levels.Length ? levels[index] : null;
    }

    public bool CanAdvanceFrom(int index)
    {
        return GetLevel(index + 1) != null;
    }
}

[Serializable]
public sealed class ArenaLevel
{
    [SerializeField] private string title = "Arena";
    [SerializeField, Min(1)] private int enemyCount = 8;
    [SerializeField, Min(0.1f)] private float spawnInterval = 1f;
    [SerializeField, Min(0.1f)] private float enemySpeed = 2.3f;
    [SerializeField, Min(1)] private int enemyHealth = 3;
    [SerializeField, Min(0)] private int cashPerEnemy = 5;
    [SerializeField] private UpgradeDefinition clearUpgrade;
    [SerializeField] private EnemyDefinition[] enemyRoster = Array.Empty<EnemyDefinition>();
    [SerializeField] private EnemyDefinition boss;

    public string Title => title;
    public int EnemyCount => Mathf.Max(1, enemyCount);
    public float SpawnInterval => Mathf.Max(0.1f, spawnInterval);
    public float EnemySpeed => Mathf.Max(0.1f, enemySpeed);
    public int EnemyHealth => Mathf.Max(1, enemyHealth);
    public int CashPerEnemy => Mathf.Max(0, cashPerEnemy);
    public UpgradeDefinition ClearUpgrade => clearUpgrade;
    public EnemyDefinition Boss => boss;
    public EnemyDefinition GetEnemy(int spawnIndex)
    {
        if (boss != null && spawnIndex == EnemyCount - 1) return boss;
        return enemyRoster != null && enemyRoster.Length > 0 ? enemyRoster[spawnIndex % enemyRoster.Length] : null;
    }
}
