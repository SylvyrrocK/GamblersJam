---
name: roguelike-systems
description: Implement or review run state, progression, currency, stats, modifiers, upgrades, rewards and merchants.
---
# Roguelike systems workflow
1. Read `AGENTS.md`, `Docs/ARCHITECTURE.md`, and relevant economy/upgrade docs.
2. Use one authoritative runtime run state; explicitly reset it for a new run and preserve it across intended scene transitions.
3. Keep static definitions separate from mutable runtime stacks/timers. Apply accepted upgrades/rewards once.
4. Validate transactions before debit; prevent negative balances and preserve a zero-currency continuation path.
5. Document transitions, Inspector setup, test steps, and verification limits.
