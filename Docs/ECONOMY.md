# Economy (provisional)

## Currency rules
Use one fictional run currency. The run-state/wallet authority owns the balance; UI and minigames cannot mutate it directly. Reject negative debits and unaffordable purchases/bets. Debit once when an action is accepted; credit once when its reward resolves. Death/new-run behavior and whether any currency persists between runs must be decided before implementation.

## Economy loop
Enemy rewards and level-clear payouts fund a choice between deterministic merchant value and higher-variance gambling. Ensure a no-cash player can still enter the next level. Avoid repeatable reward sources that can be farmed without risk.

## Tuning policy
All prices, payouts and probabilities are provisional, stored in configurable data, and validated with expected-value comparisons. The merchant should provide dependable baseline progression; gambling may create spectacular upside and meaningful downside. Record tested assumptions here after playtests; do not imply balance has been tested yet.
