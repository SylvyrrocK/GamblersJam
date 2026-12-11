using System.Collections.Generic;

public sealed class RunRewards
{
    private readonly RunWallet wallet;
    private readonly HashSet<object> claimed = new HashSet<object>();
    private readonly List<GrantedUpgrade> upgrades = new List<GrantedUpgrade>();

    private readonly struct GrantedUpgrade
    {
        public readonly UpgradeDefinition Definition;
        public readonly int FirstArena;

        public GrantedUpgrade(UpgradeDefinition definition, int firstArena)
        {
            Definition = definition;
            FirstArena = firstArena;
        }
    }

    internal RunRewards(RunWallet wallet)
    {
        this.wallet = wallet;
    }

    public bool TryGrantCash(object source, int amount)
    {
        if (source == null || claimed.Contains(source) || !wallet.TryCredit(amount))
            return false;

        claimed.Add(source);
        return true;
    }

    public bool TryGrantUpgrade(object source, UpgradeDefinition definition, int firstArena)
    {
        if (firstArena < 0 || !CanGrantUpgrade(source, definition))
            return false;

        GrantUpgrade(source, definition, firstArena);
        return true;
    }

    public bool TryPurchaseUpgrade(object source, UpgradeDefinition definition, int firstArena, int price)
    {
        if (firstArena < 0 || !CanGrantUpgrade(source, definition) || !wallet.TrySpend(price))
            return false;

        GrantUpgrade(source, definition, firstArena);
        return true;
    }

    public bool CanGrantUpgrade(object source, UpgradeDefinition definition)
    {
        if (source == null || definition == null || claimed.Contains(source))
            return false;

        int stacks = 0;
        foreach (GrantedUpgrade upgrade in upgrades)
            if (upgrade.Definition == definition)
                stacks++;

        return stacks < definition.MaxStacks;
    }

    private void GrantUpgrade(object source, UpgradeDefinition definition, int firstArena)
    {
        upgrades.Add(new GrantedUpgrade(definition, firstArena));
        claimed.Add(source);
    }

    public float ResolveStat(RunStat stat, float baseValue, int arenaIndex)
    {
        float flat = 0f;
        float additivePercent = 0f;
        float multiplier = 1f;

        foreach (GrantedUpgrade upgrade in upgrades)
        {
            int arenasSinceGrant = arenaIndex - upgrade.FirstArena;
            if (arenasSinceGrant < 0)
                continue;

            foreach (StatModifier modifier in upgrade.Definition.Modifiers)
            {
                if (modifier.Stat != stat || (modifier.DurationLevels > 0 && arenasSinceGrant >= modifier.DurationLevels))
                    continue;

                switch (modifier.Operation)
                {
                    case ModifierOperation.Flat:
                        flat += modifier.Amount;
                        break;
                    case ModifierOperation.AdditivePercent:
                        additivePercent += modifier.Amount;
                        break;
                    case ModifierOperation.Multiplier:
                        multiplier *= modifier.Amount;
                        break;
                }
            }
        }

        return (baseValue + flat) * (1f + additivePercent) * multiplier;
    }
}
