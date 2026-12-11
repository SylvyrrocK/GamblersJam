using System;
using UnityEditor;
using UnityEngine;

public static class VerifyPhase5Rules
{
    private sealed class JackpotRandom : System.Random
    {
        public override int Next(int maximum) => maximum == 100 ? 99 : 0;
    }

    private static void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
    }

    public static object Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Run these state-mutating rules checks in Edit Mode.");
        var campaign = AssetDatabase.LoadAssetAtPath<ArenaCampaign>("Assets/Data/Progression/PrototypeCampaign.asset");
        var slots = AssetDatabase.LoadAssetAtPath<CasinoGameDefinition>("Assets/Data/Casino/OverkillSlots.asset");
        Check(campaign.LevelCount == 5, "Campaign must include five arenas.");
        for (int i = 0; i < campaign.LevelCount; i++)
        {
            var level = campaign.GetLevel(i);
            for (int j = 0; j < level.EnemyCount; j++)
                Check(level.GetEnemy(j)?.Prefab != null, "Missing configured enemy at arena " + (i + 1));
            Check((level.Boss != null) == (i == 4), "Boss must occur in the final arena.");
        }
        Check(campaign.GetLevel(4).GetEnemy(campaign.GetLevel(4).EnemyCount - 1).Kind == EnemyKind.Boss, "Final spawn must be the boss.");
        var pistol = AssetDatabase.LoadAssetAtPath<WeaponDefinition>("Assets/Data/Combat/Pistol.asset");
        var shotgun = AssetDatabase.LoadAssetAtPath<WeaponDefinition>("Assets/Data/Combat/Shotgun.asset");
        Check(pistol.MagazineSize == 6 && pistol.ReloadSeconds > 0f, "Pistol needs six rounds and a manual reload duration.");
        Check(shotgun.PelletCount >= 5 && shotgun.PelletCount <= 8 && shotgun.Cooldown > pistol.Cooldown, "Shotgun spread/cooldown requirements failed.");
        var run = RunSession.Begin(campaign);
        try
        {
            run.Rewards.TryGrantCash(new object(), 100);
            run.SetWeaponAmmo(pistol, 2);
            run.EquipWeapon(1);
            Check(run.GetWeaponAmmo(pistol) == 2, "Magazine not stored on run.");
            Check(run.PrepareCasino(0) && RunSession.TakeIncomingCasino() == run, "Casino transfer failed.");
            Check(run.GetWeaponAmmo(pistol) == 2 && run.EquippedWeaponIndex == 1, "Casino lost weapon state.");
            Check(run.PrepareNextArena() && RunSession.TakeIncoming(campaign) == run && run.GetWeaponAmmo(pistol) == 2, "Arena transfer lost magazine.");
            int before = run.Wallet.Balance;
            Check(CasinoRound.TryAccept(run, slots, new JackpotRandom(), out var round) && round.Upgrade != null,
                "Jackpot did not select an eligible upgrade.");
            Check(round.TrySettle() && !round.TrySettle() && run.Wallet.Balance == before - slots.Stake + round.Payout,
                "Jackpot settlement replayed or returned wrong cash.");
            Check(!run.Rewards.CanGrantUpgrade(new object(), round.Upgrade), "Jackpot upgrade exceeded its cap.");
            for (int i = 1; i < 5; i++)
            {
                Check(CasinoRound.TryAccept(run, slots, new JackpotRandom(), out var next) && next.Upgrade != null && next.TrySettle(),
                    "Eligible jackpot reward not granted.");
            }
            Check(CasinoRound.TryAccept(run, slots, new JackpotRandom(), out var capped) && capped.Upgrade == null && capped.TrySettle(),
                "Exhausted upgrade pool should still settle the cash jackpot.");
            Check(run.ResolveStat(RunStat.Damage, 2f) == 2f
                && run.Rewards.ResolveStat(RunStat.Damage, 2f, run.ArenaIndex + 1) == 12f,
                "Jackpot stacking or next-arena activation failed.");
            return new { passed = true, arenas = campaign.LevelCount, jackpotUpgrades = 5,
                checks = "Enemy references, final boss, weapon requirements, magazine transfer, five unique capped jackpot grants, cash fallback, repeated settlement, modifier stacking" };
        }
        finally { RunSession.End(); }
    }
}
