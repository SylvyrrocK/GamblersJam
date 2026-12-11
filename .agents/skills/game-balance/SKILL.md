---
name: game-balance
description: Evaluate or tune numerical tradeoffs in arena difficulty, weapon power, upgrade stacking, shop affordability, or casino odds.
---

# Game balance

Choose a player-facing measure for the question, such as arenas to afford the first upgrade, shots to defeat a common enemy, or chance of losing the entire stake. Find the configured values or label assumed inputs as provisional. Compare the baseline and proposed change under the same conditions.

- **Shop and casino.** Derive outcome probabilities from the configured weights. When payouts include the stake, expected net cash per play is `sum(probability × total cash returned) − stake`. Report a downside and an upside alongside the mean. Compare with the guaranteed merchant choice in a common unit where possible. Describe upgrade rewards separately when their cash value is unknown. Check the zero-cash route and whether a risk-free reward can be repeated. See the [economy rules](../../../Docs/ECONOMY.md).
- **Combat and upgrades.** Compare a typical loadout with a plausible high-stack combination. Account for stacking order, projectile count, and hit assumptions when predicting damage. Identify what needs a playtest, such as hit rate or readability in a crowded arena. See the [upgrade design](../../../Docs/UPGRADES.md).

For a tuning change, adjust the smallest relevant set of authored values. Give the before-and-after measure, assumptions, and observed playtest results where available.
