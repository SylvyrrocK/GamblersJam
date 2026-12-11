using System;
using System.Collections.Generic;

// One accepted wager. The caller settles it before starting a visual reveal.
public sealed class CasinoRound
{
    private readonly RunSession run;
    private readonly object rewardSource = new object();
    private readonly object upgradeSource = new object();
    private bool cashSettled;
    private bool upgradeSettled;
    public CasinoGameDefinition.Outcome Outcome { get; }
    public int Stake { get; }
    public int Payout { get; }
    public UpgradeDefinition Upgrade { get; }
    public bool Settled { get; private set; }

    private CasinoRound(RunSession run, CasinoGameDefinition.Outcome outcome, int stake, UpgradeDefinition upgrade)
    {
        this.run = run;
        Outcome = outcome;
        Stake = stake;
        Payout = outcome.Payout;
        Upgrade = upgrade;
    }

    public static bool TryAccept(RunSession run, CasinoGameDefinition game, Random random, out CasinoRound round)
    {
        round = null;
        if (run == null || game == null || random == null || !game.TryValidate(out int weight, out int maximumPayout)
            || run.Wallet.Balance < game.Stake || maximumPayout > int.MaxValue - (run.Wallet.Balance - game.Stake))
            return false;

        int ticket = random.Next(weight);
        for (int i = 0; i < game.OutcomeCount; i++)
        {
            CasinoGameDefinition.Outcome outcome = game.GetOutcome(i);
            if (ticket < outcome.Weight)
            {
                var upgrades = new List<UpgradeDefinition>();
                object eligibilitySource = new object();
                for (int j = 0; j < outcome.UpgradeCount; j++)
                {
                    UpgradeDefinition candidate = outcome.GetUpgrade(j);
                    if (run.Rewards.CanGrantUpgrade(eligibilitySource, candidate) && !upgrades.Contains(candidate))
                        upgrades.Add(candidate);
                }
                UpgradeDefinition upgrade = upgrades.Count > 0 ? upgrades[random.Next(upgrades.Count)] : null;
                if (!run.Wallet.TrySpend(game.Stake))
                    return false;
                round = new CasinoRound(run, outcome, game.Stake, upgrade);
                return true;
            }
            ticket -= outcome.Weight;
        }
        return false;
    }

    public bool TrySettle()
    {
        if (Settled) return false;
        if (!cashSettled)
        {
            if (Payout > 0 && !run.Rewards.TryGrantCash(rewardSource, Payout)) return false;
            cashSettled = true;
        }
        if (!upgradeSettled)
        {
            if (Upgrade != null && !run.Rewards.TryGrantUpgrade(upgradeSource, Upgrade, run.ArenaIndex + 1)) return false;
            upgradeSettled = true;
        }
        Settled = true;
        return true;
    }
}
