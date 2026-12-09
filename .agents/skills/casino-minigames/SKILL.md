---
name: casino-minigames
description: Implement or review fictional-currency gambling games and their wallet/reward integration.
---
# Casino minigame workflow
1. Read `AGENTS.md`, `Docs/ARCHITECTURE.md`, and `Docs/ECONOMY.md`.
2. Use a shared small lifecycle: validate bet, accept/debit once, resolve once, route reward through the reward service.
3. Keep configurable outcomes separate from visual animation; prevent input while a bet is unresolved.
4. Use fictional currency only. Make probabilities testable and review expected value against merchant upgrades.
5. Document UI/Inspector wiring, manual edge-case tests, and verification limits.
