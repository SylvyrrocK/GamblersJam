# Economy (provisional)

## Currency rules
Use one fictional run currency. By default the first arena drops up to $40 and the second up to $60. Only physically collected drops are credited. The wallet survives all five arenas and casino visits. Victory and defeat show the run's balance, and a fresh run starts at $0. `RunWallet.TrySpend` rejects zero, negative, and unaffordable debits. Cash rewards are credited through `RunRewards` once per source. Moving on to the next arena is free.

The merchant draws three unique stat offers at $25 each and stocks Heavy Rounds for $35. Stock is generated once per visit. A successful purchase consumes the listing and targets the next arena. The shared hub character immediately uses those upcoming stats so the purchase can be tried before leaving. Failed purchases leave the wallet and stock as they were.

## Economy loop
Enemy rewards and level-clear payouts fund a choice between deterministic merchant value and higher-variance gambling. Ensure a no-cash player can still enter the next level. Avoid repeatable reward sources that can be farmed without risk.

## Phase 4 slots (provisional tuning)

`Assets/Data/Casino/OverkillSlots.asset` defines a $5 stake and a 1.5-second reveal. Outcomes are weighted results selected before animation. The reel strings illustrate those results rather than simulate three independent reels.

| Outcome | Probability | Total cash returned | Net change |
| --- | --- | --- | --- |
| No match | 65% | $0 | -$5 |
| Pair | 20% | $5 | $0 |
| Triple BAR | 10% | $15 | +$10 |
| Jackpot | 5% | $40 plus one eligible jackpot upgrade | +$35 plus upgrade |

Returns include the stake. With $10, a $5 spin returning $15 leaves $20. The expected return is `0.65 × 0 + 0.20 × 5 + 0.10 × 15 + 0.05 × 40 = $4.50`, or an expected net loss of $0.50 per spin (90% return). A single spin risks $5 and can earn a net $35, enough for Heavy Rounds. Five spins cost $25 in stakes, the same as a stat offer, with expected net loss $2.50 and no guaranteed upgrade. These calculations are not a playtested balance claim.

A wager validates funds, positive stake, positive weights, nonnegative returns, and wallet capacity before debit. It settles before the reveal and cannot pay twice. Closing or reopening the machine does not reroll. The spin button is unavailable during the reveal or without funds. The player can close the machine and use the free exit even after spending the last cash.

Phase 5 adds an eligible upgrade to the jackpot cash return. The $4.50 expected cash return is unchanged. No cash value is assigned to the rare upgrade in that calculation; overall gambling value needs a playtest against the expanded merchant and combat content. Already capped jackpot upgrades are excluded, with a cash-only fallback after all five are owned.

## Phase 5 provisional combat baseline

| Weapon | Base damage | Attack cooldown | Constraint |
| --- | --- | --- | --- |
| Dagger | 5 per target | 0.65 seconds | 1.35-unit reach, 100-degree frontal sweep |
| Pistol | 2 | 0.30 seconds | Six rounds, R reload takes 1.25 seconds |
| Shotgun | 1 per pellet | 1.10 seconds | Seven pellets across 32 degrees, no magazine |

All weapons are available from the beginning with the dagger selected. Reserve ammunition is unlimited. At base values the first goon (3 health) takes one dagger hit, two pistol hits, or three shotgun pellets. Shotgun damage depends on how many pellets connect. Existing velocity tuning (8) seeds the pistol definition when it is first created. These are implementation baselines, not a balance verdict.

The campaign has quotas of 8, 10, 14, 18, and 9. Gunners appear from Arena 2 and chargers from Arena 3. Arena 5 has eight guards and the Pit Boss. Existing first/second arena health and speed values are retained. The boss has 12 times its arena's base enemy health and drops five times the normal cash. Cash pickups have a 0.45-unit base trigger radius and remain subject to the three-second collection window.

## Tuning policy
All prices, payouts and probabilities are provisional, stored in configurable data, and validated with expected-value comparisons. The merchant should provide dependable baseline progression; gambling may create spectacular upside and meaningful downside. Record tested assumptions here after playtests; do not imply balance has been tested yet.
