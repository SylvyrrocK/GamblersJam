using UnityEngine;

public enum WeaponKind { Dagger, Pistol, Shotgun }

[CreateAssetMenu(menuName = "House of Overkill/Weapon")]
public sealed class WeaponDefinition : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField] private WeaponKind kind;
    [SerializeField, Min(1)] private int damage = 1;
    [SerializeField, Min(0.05f)] private float cooldown = 0.65f;
    [SerializeField, Min(0f)] private float projectileSpeed = 8f;
    [SerializeField, Min(0f)] private float range = 1.35f;
    [SerializeField, Range(1, 24)] private int pelletCount = 1;
    [SerializeField, Range(0f, 160f)] private float spreadAngle;
    [SerializeField, Min(0), Tooltip("Zero means no magazine or reload.")] private int magazineSize;
    [SerializeField, Min(0f)] private float reloadSeconds;
    [SerializeField, Range(1f, 180f)] private float meleeArc = 100f;

    public string DisplayName => displayName;
    public WeaponKind Kind => kind;
    public int Damage => Mathf.Max(1, damage);
    public float Cooldown => Mathf.Max(0.05f, cooldown);
    public float ProjectileSpeed => Mathf.Max(0.1f, projectileSpeed);
    public float Range => Mathf.Max(0.1f, range);
    public int PelletCount => Mathf.Clamp(pelletCount, 1, 24);
    public float SpreadAngle => Mathf.Clamp(spreadAngle, 0f, 160f);
    public int MagazineSize => Mathf.Max(0, magazineSize);
    public float ReloadSeconds => Mathf.Max(0.1f, reloadSeconds);
    public float MeleeArc => Mathf.Clamp(meleeArc, 1f, 180f);
}
