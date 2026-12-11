using System;
using UnityEngine;

public interface IDamageable
{
    bool ApplyDamage(int amount);
}

public sealed class Health : MonoBehaviour, IDamageable
{
    [SerializeField, Min(1)] private int maximumHealth = 3;
    [SerializeField, Min(0f)] private float invulnerabilitySeconds;

    private float nextDamageTime;
    private int arenaMaximum;

    public int CurrentHealth { get; private set; }
    public int BaseMaximumHealth => maximumHealth;
    public int MaximumHealth => arenaMaximum > 0 ? arenaMaximum : maximumHealth;
    public event Action<Health> Died;
    public event Action<Health> Damaged;

    private void Awake()
    {
        CurrentHealth = maximumHealth;
    }

    public void Configure(int health, float invulnerability = 0f)
    {
        maximumHealth = Mathf.Max(1, health);
        arenaMaximum = 0;
        invulnerabilitySeconds = Mathf.Max(0f, invulnerability);
        ResetHealth();
    }

    public void ResetHealth()
    {
        CurrentHealth = MaximumHealth;
        nextDamageTime = 0f;
    }

    public void RestoreForArena(int maximum, int current)
    {
        arenaMaximum = Mathf.Max(1, maximum);
        CurrentHealth = Mathf.Clamp(current, 0, arenaMaximum);
        nextDamageTime = 0f;
    }

    public bool ApplyDamage(int amount)
    {
        if (amount <= 0 || CurrentHealth <= 0 || Time.time < nextDamageTime)
            return false;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        nextDamageTime = Time.time + invulnerabilitySeconds;
        Damaged?.Invoke(this);

        if (CurrentHealth == 0)
            Died?.Invoke(this);

        return true;
    }
}
