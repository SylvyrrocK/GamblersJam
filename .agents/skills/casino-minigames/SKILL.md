---
name: casino-minigames
description: Design, implement, or review a fictional-currency minigame when the task involves accepting a wager, selecting an outcome, or settling a round.
---

# Casino minigames

Trace a round from the player's input to the final wallet balance or upgrade. Locate the actual wallet and reward entry points first. The [architecture proposal](../../../Docs/ARCHITECTURE.md) describes intended ownership. The [economy rules](../../../Docs/ECONOMY.md) define how fictional currency moves.

- Before accepting a wager, check the stake, available funds, usable outcome table, and whether a round is already active. A rejected request leaves the balance unchanged. Guard acceptance in game logic so a second input cannot debit again.
- Debit the accepted stake once. Select the result once from configured outcomes and route its payout or upgrade through the progression owner. The reveal displays that result. Check interruption or re-entry between debit and reveal so an accepted wager cannot disappear or pay twice.
- State whether a displayed payout includes the returned stake. With 10 cash, a stake of 3, and a total payout of 6, the final balance is 13. Check the balance after a repeated reveal and after a loss. A player who spends their last cash can still advance.
