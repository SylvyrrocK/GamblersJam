using System;
using System.Collections.Generic;
using UnityEngine;

// Append entries to preserve existing serialized stat values.
public enum RunStat { MaxHealth, MoveSpeed, Damage, FireRate, ProjectileSpeed, AttackRange, ReloadSpeed, PickupRange, ProjectileCount }
public enum ModifierOperation { Flat, AdditivePercent, Multiplier }
public enum UpgradeRarity { Common, Uncommon, Rare }

[Serializable]
public struct StatModifier
{
    [SerializeField] private RunStat stat;
    [SerializeField] private ModifierOperation operation;
    [SerializeField] private float amount;
    [SerializeField, Min(0)] private int durationLevels;

    public RunStat Stat => stat;
    public ModifierOperation Operation => operation;
    public float Amount => amount;
    public int DurationLevels => durationLevels;
}

[CreateAssetMenu(menuName = "House of Overkill/Upgrade")]
public sealed class UpgradeDefinition : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField, TextArea] private string description;
    [SerializeField] private UpgradeRarity rarity;
    [SerializeField, Min(1)] private int maxStacks = 1;
    [SerializeField] private StatModifier[] modifiers = Array.Empty<StatModifier>();

    public string DisplayName => displayName;
    public string Description => description;
    public UpgradeRarity Rarity => rarity;
    public int MaxStacks => Mathf.Max(1, maxStacks);
    public IReadOnlyList<StatModifier> Modifiers => modifiers;
}
