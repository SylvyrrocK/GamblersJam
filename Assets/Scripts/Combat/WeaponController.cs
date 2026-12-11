using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class WeaponController : MonoBehaviour
{
    // Kept for older scenes/builders. The arsenal uses authored definitions once assigned.
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField, Min(0.1f)] private float shotsPerSecond = 4f;
    [SerializeField, Min(0.1f), Tooltip("Fallback when Arsenal is empty. With a loadout, tune projectile speed on the weapon asset.")] private float projectileSpeed = 15f;
    [SerializeField, Min(1)] private int projectileDamage = 1;
    [SerializeField, Min(0.1f)] private float muzzleDistance = 0.65f;
    [Header("Weapon loadout - tune the referenced assets")]
    [SerializeField] private WeaponDefinition[] arsenal = Array.Empty<WeaponDefinition>();
    [Header("Presentation")]
    [SerializeField] private GameObject bladeVisual;
    [SerializeField] private GameObject gunVisual;
    [SerializeField] private LineRenderer swingArc;

    private readonly Collider2D[] meleeHits = new Collider2D[128];
    private readonly HashSet<Health> hitTargets = new HashSet<Health>();
    private float[] nextAttack;
    private float fallbackNextAttack;
    private float reloadEndsAt;
    private float swingEndsAt;
    private RunSession run;
    private int statArenaIndex;
    private int selected;

    public event Action Changed;
    public WeaponDefinition CurrentWeapon => selected >= 0 && selected < arsenal.Length ? arsenal[selected] : null;
    public int SelectedIndex => selected;
    public int WeaponCount => arsenal.Length;
    public bool IsReloading { get; private set; }
    public int Ammo => CurrentWeapon != null && CurrentWeapon.MagazineSize > 0 ? run?.GetWeaponAmmo(CurrentWeapon) ?? CurrentWeapon.MagazineSize : -1;
    public int Damage => Mathf.Clamp(Mathf.RoundToInt(Resolve(RunStat.Damage, CurrentWeapon != null ? CurrentWeapon.Damage : projectileDamage)), 1, 100000);
    public float FireRate => Mathf.Clamp(Resolve(RunStat.FireRate, CurrentWeapon != null ? 1f / CurrentWeapon.Cooldown : shotsPerSecond), 0.1f, 20f);
    public float ProjectileSpeed => Mathf.Max(0.1f, Resolve(RunStat.ProjectileSpeed, CurrentWeapon != null ? CurrentWeapon.ProjectileSpeed : projectileSpeed));
    public float MeleeRange => Mathf.Clamp(Resolve(RunStat.AttackRange, CurrentWeapon != null ? CurrentWeapon.Range : 1.35f), 0.1f, 4f);
    public int ProjectileCount => Mathf.Clamp(Mathf.RoundToInt(Resolve(RunStat.ProjectileCount, CurrentWeapon != null ? CurrentWeapon.PelletCount : 1)), 1, 24);
    public float ReloadDuration => CurrentWeapon == null ? 0f : CurrentWeapon.ReloadSeconds / Mathf.Clamp(Resolve(RunStat.ReloadSpeed, 1f), 0.1f, 5f);

    private float Resolve(RunStat stat, float value) => run != null ? run.Rewards.ResolveStat(stat, value, statArenaIndex) : value;

    private void Awake()
    {
        nextAttack = new float[arsenal.Length];
        RefreshVisual();
    }

    private void Update()
    {
        if (IsReloading && Time.time >= reloadEndsAt)
        {
            run?.SetWeaponAmmo(CurrentWeapon, CurrentWeapon.MagazineSize);
            IsReloading = false;
            Changed?.Invoke();
        }
        if (swingArc != null && swingArc.enabled && Time.time >= swingEndsAt)
            swingArc.enabled = false;
    }

    private void OnDisable()
    {
        IsReloading = false;
        if (swingArc != null) swingArc.enabled = false;
    }

    public void Configure(Projectile projectile, float fireRate, float speed, int damage)
    {
        projectilePrefab = projectile;
        shotsPerSecond = Mathf.Max(0.1f, fireRate);
        projectileSpeed = Mathf.Max(0.1f, speed);
        projectileDamage = Mathf.Max(1, damage);
    }

    public void ApplyRunStats(RunSession session, int arenaIndex = -1)
    {
        run = session;
        statArenaIndex = arenaIndex >= 0 ? arenaIndex : session.ArenaIndex;
        selected = Mathf.Clamp(session.EquippedWeaponIndex, 0, Mathf.Max(0, arsenal.Length - 1));
        nextAttack = new float[arsenal.Length];
        IsReloading = false;
        RefreshVisual();
        Changed?.Invoke();
    }

    public void RefreshStats() => Changed?.Invoke();

    public bool TryEquip(int index)
    {
        if (index < 0 || index >= arsenal.Length || arsenal[index] == null || index == selected)
            return false;
        selected = index;
        run?.EquipWeapon(index);
        IsReloading = false;
        RefreshVisual();
        Changed?.Invoke();
        return true;
    }

    private void RefreshVisual()
    {
        bool melee = CurrentWeapon != null && CurrentWeapon.Kind == WeaponKind.Dagger;
        if (bladeVisual != null) bladeVisual.SetActive(melee);
        if (gunVisual != null) gunVisual.SetActive(!melee);
        if (swingArc != null) swingArc.enabled = false;
    }

    public bool TryReload()
    {
        if (run == null || CurrentWeapon == null || CurrentWeapon.MagazineSize <= 0 || IsReloading || Ammo >= CurrentWeapon.MagazineSize)
            return false;
        IsReloading = true;
        reloadEndsAt = Time.time + ReloadDuration;
        Changed?.Invoke();
        return true;
    }

    public bool TryFire(Vector2 origin, Vector2 direction)
    {
        float readyAt = CurrentWeapon != null ? nextAttack[selected] : fallbackNextAttack;
        if (IsReloading || Time.time < readyAt || direction.sqrMagnitude < 0.001f)
            return false;
        if (Ammo == 0)
        {
            TryReload();
            return false;
        }
        bool melee = CurrentWeapon != null && CurrentWeapon.Kind == WeaponKind.Dagger;
        if (!melee && projectilePrefab == null) return false;
        if (CurrentWeapon != null) nextAttack[selected] = Time.time + 1f / FireRate;
        else fallbackNextAttack = Time.time + 1f / FireRate;
        if (Ammo > 0) run?.SetWeaponAmmo(CurrentWeapon, Ammo - 1);
        Vector2 normalized = direction.normalized;
        if (melee)
            Swing(origin, normalized);
        else
        {
            int count = ProjectileCount;
            float spread = CurrentWeapon != null ? CurrentWeapon.SpreadAngle : 0f;
            if (count > 1 && spread < 1f) spread = 12f;
            for (int i = 0; i < count; i++)
            {
                float angle = count == 1 ? 0f : Mathf.Lerp(-spread * 0.5f, spread * 0.5f, (float)i / (count - 1));
                Vector2 pelletDirection = Quaternion.Euler(0f, 0f, angle) * normalized;
                var projectile = Instantiate(projectilePrefab, origin + normalized * muzzleDistance, Quaternion.identity);
                projectile.Launch(pelletDirection, ProjectileSpeed, Damage);
            }
        }
        if (Ammo == 0) TryReload();
        else Changed?.Invoke();
        return true;
    }

    private void Swing(Vector2 origin, Vector2 direction)
    {
        var filter = ContactFilter2D.noFilter;
        filter.useTriggers = false;
        int count = Physics2D.OverlapCircle(origin, MeleeRange, filter, meleeHits);
        hitTargets.Clear();
        float threshold = Mathf.Cos(CurrentWeapon.MeleeArc * 0.5f * Mathf.Deg2Rad);
        for (int i = 0; i < count; i++)
        {
            EnemyChaser enemy = meleeHits[i].GetComponentInParent<EnemyChaser>();
            if (enemy == null) continue;
            Vector2 toTarget = (Vector2)meleeHits[i].ClosestPoint(origin) - origin;
            if (toTarget.sqrMagnitude > 0.001f && Vector2.Dot(direction, toTarget.normalized) < threshold) continue;
            Health target = enemy.GetComponent<Health>();
            if (hitTargets.Add(target)) target.ApplyDamage(Damage);
        }
        if (swingArc == null) return;
        swingArc.positionCount = 17;
        for (int i = 0; i < 17; i++)
        {
            float angle = Mathf.Lerp(-CurrentWeapon.MeleeArc * 0.5f, CurrentWeapon.MeleeArc * 0.5f, i / 16f);
            Vector2 point = origin + (Vector2)(Quaternion.Euler(0f, 0f, angle) * direction) * MeleeRange;
            swingArc.SetPosition(i, new Vector3(point.x, point.y, 0f));
        }
        swingArc.enabled = true;
        swingEndsAt = Time.time + 0.14f;
    }
}
