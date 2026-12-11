using UnityEngine;

public enum EnemyKind { Chaser, Gunner, Charger, Boss }

[CreateAssetMenu(menuName = "House of Overkill/Enemy")]
public sealed class EnemyDefinition : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField] private EnemyKind kind;
    [SerializeField] private EnemyChaser prefab;
    [SerializeField, Min(0.1f)] private float healthMultiplier = 1f;
    [SerializeField, Min(0.1f)] private float speedMultiplier = 1f;
    [SerializeField] private Color tint = Color.white;
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField, Min(0.2f)] private float attackInterval = 2.2f;
    [SerializeField, Min(0.1f)] private float projectileSpeed = 4.5f;
    [SerializeField, Min(0.1f)] private float preferredDistance = 3.5f;
    [SerializeField, Min(0.1f)] private float chargeWindup = 0.65f;
    [SerializeField, Min(0.1f)] private float chargeDuration = 0.35f;
    [SerializeField, Min(1f)] private float chargeMultiplier = 3.5f;

    public string DisplayName => displayName;
    public EnemyKind Kind => kind;
    public EnemyChaser Prefab => prefab;
    public float HealthMultiplier => Mathf.Max(0.1f, healthMultiplier);
    public float SpeedMultiplier => Mathf.Max(0.1f, speedMultiplier);
    public Color Tint => tint;
    public Projectile ProjectilePrefab => projectilePrefab;
    public float AttackInterval => Mathf.Max(0.2f, attackInterval);
    public float ProjectileSpeed => Mathf.Max(0.1f, projectileSpeed);
    public float PreferredDistance => Mathf.Max(0.1f, preferredDistance);
    public float ChargeWindup => Mathf.Max(0.1f, chargeWindup);
    public float ChargeDuration => Mathf.Max(0.1f, chargeDuration);
    public float ChargeMultiplier => Mathf.Max(1f, chargeMultiplier);
}
