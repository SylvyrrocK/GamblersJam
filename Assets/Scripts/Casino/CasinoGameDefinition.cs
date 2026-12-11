using System;
using UnityEngine;

[CreateAssetMenu(menuName = "House of Overkill/Casino Game")]
public sealed class CasinoGameDefinition : ScriptableObject
{
    [Serializable]
    public sealed class Outcome
    {
        [SerializeField] private string displayName;
        [SerializeField] private string reels;
        [SerializeField, Min(1)] private int weight = 1;
        [SerializeField, Min(0), Tooltip("Total cash returned, including the stake.")] private int payout;
        [SerializeField] private UpgradeDefinition[] upgradePool = Array.Empty<UpgradeDefinition>();

        public string DisplayName => displayName;
        public string Reels => reels;
        public int Weight => weight;
        public int Payout => payout;
        public int UpgradeCount => upgradePool?.Length ?? 0;
        public UpgradeDefinition GetUpgrade(int index) => upgradePool[index];
    }

    [SerializeField] private string displayName = "OVERKILL SLOTS";
    [SerializeField, Min(1)] private int stake = 5;
    [SerializeField, Min(0.1f)] private float revealSeconds = 1.5f;
    [SerializeField] private Outcome[] outcomes = Array.Empty<Outcome>();

    public string DisplayName => displayName;
    public int Stake => stake;
    public float RevealSeconds => revealSeconds;
    public int OutcomeCount => outcomes.Length;
    public Outcome GetOutcome(int index) => outcomes[index];

    public bool TryValidate(out int totalWeight, out int maximumPayout)
    {
        totalWeight = 0;
        maximumPayout = 0;
        if (stake <= 0 || !float.IsFinite(revealSeconds) || revealSeconds <= 0f || outcomes == null || outcomes.Length == 0)
            return false;

        foreach (Outcome outcome in outcomes)
        {
            if (outcome == null || outcome.Weight <= 0 || outcome.Payout < 0 || outcome.Weight > int.MaxValue - totalWeight)
                return false;
            totalWeight += outcome.Weight;
            maximumPayout = Math.Max(maximumPayout, outcome.Payout);
        }
        return true;
    }
}
