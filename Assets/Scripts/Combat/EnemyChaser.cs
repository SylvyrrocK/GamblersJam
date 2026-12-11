using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public sealed class EnemyChaser : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float moveSpeed = 2.3f;
    [SerializeField, Min(1)] private int contactDamage = 1;
    [SerializeField, Min(0.1f)] private float contactInterval = 0.75f;
    [SerializeField, Min(0)] private int cashReward = 5;

    private Rigidbody2D body;
    private Health health;
    private SpriteRenderer sprite;
    private Transform player;
    private ArenaLoop arenaLoop;
    private ArenaSpawner spawner;
    private EnemyDefinition definition;
    private float nextContactTime;
    private float nextAttackTime;
    private float phaseEndsAt;
    private Vector2 chargeDirection;
    private int chargePhase;
    private int attackNumber;

    public EnemyDefinition Definition => definition;
    public Health Health => health;
    public bool IsBoss => definition != null && definition.Kind == EnemyKind.Boss;
    public bool IsWindingUp => chargePhase == 1;
    public bool IsCharging => chargePhase == 2;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        sprite = GetComponent<SpriteRenderer>();
    }

    private void OnEnable() => health.Died += HandleDeath;
    private void OnDisable() => health.Died -= HandleDeath;

    public void Initialize(Transform target, ArenaLoop loop, ArenaSpawner owner, float speed, int reward,
        EnemyDefinition enemyDefinition = null)
    {
        player = target;
        arenaLoop = loop;
        spawner = owner;
        definition = enemyDefinition;
        moveSpeed = Mathf.Max(0.1f, speed) * (definition != null ? definition.SpeedMultiplier : 1f);
        cashReward = Mathf.Max(0, reward);
        nextAttackTime = Time.time + (definition != null ? definition.AttackInterval : 1f);
        chargePhase = 0;
        if (definition != null && sprite != null) sprite.color = definition.Tint;
        health.ResetHealth();
    }

    private void FixedUpdate()
    {
        if (player == null || arenaLoop == null || !arenaLoop.IsRunning || health.CurrentHealth <= 0)
            return;
        Vector2 offset = (Vector2)player.position - body.position;
        Vector2 direction = offset.normalized;
        EnemyKind kind = definition != null ? definition.Kind : EnemyKind.Chaser;
        if (kind == EnemyKind.Gunner)
        {
            float distance = offset.magnitude;
            float desired = definition.PreferredDistance;
            direction *= distance > desired + 0.4f ? 1f : distance < desired - 0.4f ? -1f : 0f;
            if (Time.time >= nextAttackTime) Shoot(offset.normalized, false);
        }
        else if (kind == EnemyKind.Charger)
        {
            if (chargePhase == 0 && Time.time >= nextAttackTime)
            {
                chargePhase = 1;
                phaseEndsAt = Time.time + definition.ChargeWindup;
                chargeDirection = direction;
                if (sprite != null) sprite.color = Color.white;
                transform.up = chargeDirection;
            }
            if (chargePhase == 1)
            {
                direction = Vector2.zero;
                if (Time.time >= phaseEndsAt)
                {
                    chargePhase = 2;
                    phaseEndsAt = Time.time + definition.ChargeDuration;
                    if (sprite != null) sprite.color = definition.Tint;
                }
            }
            if (chargePhase == 2)
            {
                direction = chargeDirection * definition.ChargeMultiplier;
                if (Time.time >= phaseEndsAt)
                {
                    chargePhase = 0;
                    nextAttackTime = Time.time + definition.AttackInterval;
                    direction = Vector2.zero;
                }
            }
        }
        else if (kind == EnemyKind.Boss && Time.time >= nextAttackTime)
            Shoot(offset.normalized, true);

        body.MovePosition(body.position + direction * moveSpeed * Time.fixedDeltaTime);
    }

    private void Shoot(Vector2 direction, bool boss)
    {
        nextAttackTime = Time.time + definition.AttackInterval;
        if (definition.ProjectilePrefab == null) return;
        bool radial = boss && ++attackNumber % 3 == 0;
        int count = radial ? 12 : boss ? 5 : 1;
        for (int i = 0; i < count; i++)
        {
            float angle = radial ? i * 360f / count : count == 1 ? 0f : Mathf.Lerp(-28f, 28f, i / (float)(count - 1));
            Vector2 shotDirection = Quaternion.Euler(0f, 0f, angle) * direction;
            var shot = Instantiate(definition.ProjectilePrefab, body.position + shotDirection * 0.65f, Quaternion.identity);
            spawner.TrackProjectile(shot);
            shot.Launch(shotDirection, definition.ProjectileSpeed, 1, true);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (arenaLoop == null || !arenaLoop.IsRunning || Time.time < nextContactTime)
            return;
        PlayerController target = collision.collider.GetComponentInParent<PlayerController>();
        if (target == null) return;
        target.ReceiveContactDamage(IsBoss ? Mathf.Max(2, contactDamage) : contactDamage);
        nextContactTime = Time.time + contactInterval;
    }

    private void HandleDeath(Health deadHealth)
    {
        if (arenaLoop != null && arenaLoop.IsRunning && spawner != null)
        {
            spawner.DropCash(transform.position, cashReward);
            arenaLoop.RegisterEnemyDefeated();
        }
        Destroy(gameObject);
    }
}
