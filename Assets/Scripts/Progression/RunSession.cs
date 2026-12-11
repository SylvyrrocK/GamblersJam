using UnityEngine;
using System.Collections.Generic;

public sealed class RunSession
{
    private enum Transfer { None, Casino, Arena }
    private Transfer transfer;
    private readonly Dictionary<WeaponDefinition, int> magazines = new Dictionary<WeaponDefinition, int>();
    public int EquippedWeaponIndex { get; private set; }

    public void EquipWeapon(int index) => EquippedWeaponIndex = Mathf.Max(0, index);
    public int GetWeaponAmmo(WeaponDefinition weapon) => magazines.TryGetValue(weapon, out int ammo) ? ammo : weapon.MagazineSize;
    public void SetWeaponAmmo(WeaponDefinition weapon, int ammo)
    {
        if (weapon != null && weapon.MagazineSize > 0)
            magazines[weapon] = Mathf.Clamp(ammo, 0, weapon.MagazineSize);
    }

    public static RunSession Current { get; private set; }
    public ArenaCampaign Campaign { get; }
    public RunWallet Wallet { get; }
    public RunRewards Rewards { get; }
    public int ArenaIndex { get; private set; }
    public int? CurrentHealth { get; private set; }
    public int MaximumHealth { get; private set; }
    public int TotalDefeated { get; private set; }
    public float StartedAt { get; }
    public bool HasNextArena => Campaign != null && Campaign.CanAdvanceFrom(ArenaIndex);
    public int ReturnArenaBuildIndex { get; private set; } = -1;

    private RunSession(ArenaCampaign campaign)
    {
        Campaign = campaign;
        Wallet = new RunWallet();
        Rewards = new RunRewards(Wallet);
        StartedAt = Time.time;
    }

    public static RunSession Begin(ArenaCampaign campaign)
    {
        Current = new RunSession(campaign);
        return Current;
    }

    public static RunSession TakeIncoming(ArenaCampaign campaign)
    {
        if (Current == null || Current.transfer != Transfer.Arena || Current.Campaign != campaign)
            return null;

        Current.transfer = Transfer.None;
        return Current;
    }

    public static RunSession TakeIncomingCasino()
    {
        if (Current == null || Current.transfer != Transfer.Casino)
            return null;

        Current.transfer = Transfer.None;
        return Current;
    }

    public static void End()
    {
        Current = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        End();
    }

    public bool PrepareCasino(int arenaBuildIndex)
    {
        if (transfer != Transfer.None || arenaBuildIndex < 0)
            return false;

        ReturnArenaBuildIndex = arenaBuildIndex;
        transfer = Transfer.Casino;
        return true;
    }

    public bool PrepareNextArena()
    {
        if (transfer != Transfer.None || !HasNextArena)
            return false;

        ArenaIndex++;
        transfer = Transfer.Arena;
        return true;
    }

    public void RecordHealth(Health health)
    {
        CurrentHealth = health.CurrentHealth;
        MaximumHealth = health.MaximumHealth;
    }

    public void RecordDefeat()
    {
        TotalDefeated++;
    }

    public float ResolveStat(RunStat stat, float baseValue)
    {
        return Rewards.ResolveStat(stat, baseValue, ArenaIndex);
    }
}
