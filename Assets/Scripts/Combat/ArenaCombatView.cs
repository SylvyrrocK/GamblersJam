using TMPro;
using UnityEngine;

public sealed class ArenaCombatView : MonoBehaviour
{
    [SerializeField] private WeaponController weapon;
    [SerializeField] private ArenaSpawner spawner;
    [SerializeField] private TMP_Text status;
    [SerializeField] private TMP_Text bossText;
    [SerializeField] private PlayerController player;
    [SerializeField] private TMP_Text stats;
    private EnemyChaser boss;

    private void OnEnable()
    {
        weapon.Changed += Refresh;
        if (spawner != null) spawner.BossSpawned += SetBoss;
    }

    private void OnDisable()
    {
        weapon.Changed -= Refresh;
        if (spawner != null) spawner.BossSpawned -= SetBoss;
        UnsubscribeBoss();
    }

    private void Start()
    {
        Refresh();
        if (spawner != null && spawner.Boss != null) SetBoss(spawner.Boss);
        else if (bossText != null) bossText.gameObject.SetActive(false);
    }

    private void Refresh()
    {
        var current = weapon.CurrentWeapon;
        if (current == null) { status.text = ""; return; }
        status.text = current.DisplayName.ToUpperInvariant() + "   /   "
            + (weapon.IsReloading ? "RELOADING..." : current.MagazineSize > 0
                ? weapon.Ammo + " / " + current.MagazineSize + (weapon.Ammo == 0 ? "   PRESS R" : "")
                : current.Kind == WeaponKind.Dagger ? "MELEE" : weapon.ProjectileCount + " PELLETS")
            + "   /   DMG " + weapon.Damage;
        if (stats != null && player != null)
        {
            stats.text = "HP " + player.Health.CurrentHealth + "/" + player.Health.MaximumHealth
                + "   |   MOVE " + player.MoveSpeed.ToString("0.##")
                + "   |   ATTACKS/s " + weapon.FireRate.ToString("0.##")
                + (current.Kind == WeaponKind.Dagger ? "   |   REACH " + weapon.MeleeRange.ToString("0.##")
                    : "   |   PELLETS " + weapon.ProjectileCount + "   |   SPEED " + weapon.ProjectileSpeed.ToString("0.##")
                    + (current.MagazineSize > 0 ? "   |   RELOAD " + weapon.ReloadDuration.ToString("0.##") + "s" : ""));
        }
    }

    private void SetBoss(EnemyChaser enemy)
    {
        UnsubscribeBoss();
        boss = enemy;
        boss.Health.Damaged += RefreshBoss;
        boss.Health.Died += HideBoss;
        bossText.gameObject.SetActive(true);
        RefreshBoss(boss.Health);
    }

    private void UnsubscribeBoss()
    {
        if (boss == null) return;
        boss.Health.Damaged -= RefreshBoss;
        boss.Health.Died -= HideBoss;
        boss = null;
    }

    private void RefreshBoss(Health health) => bossText.text = "THE PIT BOSS    " + health.CurrentHealth + " / " + health.MaximumHealth;
    private void HideBoss(Health health) => bossText.gameObject.SetActive(false);
}
