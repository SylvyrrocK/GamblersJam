---
name: roguelike-systems
description: Design, implement, or review the systems that own run progress, wallet transactions, merchant purchases, upgrade stacks, or temporary modifiers.
---

# Roguelike systems

Identify which object owns the affected state, who can change it, and how long it lives. Verify the implementation against the [architecture proposal](../../../Docs/ARCHITECTURE.md). In a design task, identify any missing owner or contract as a proposal.

- **Run transitions.** Preserve run state on the trip from arena to casino and back. On restart, reset run-scoped data and honor any agreed carryover. Check that revisiting a scene cannot create a second owner or replay its clear reward.
- **Purchases and rewards.** Trace eligibility, affordability, debit, and grant. Validate the offer before charging. A rejection changes nothing. Repeated delivery of the same accepted purchase grants its effect once. Keep the next arena reachable at zero cash. See the [economy rules](../../../Docs/ECONOMY.md).
- **Upgrades.** Keep authored definitions in assets and stacks or remaining time in the run. Use the same stacking and cap rules for the preview and applied result. Where behavior is undecided, make the proposed rule explicit. See the [upgrade design](../../../Docs/UPGRADES.md).

Verify the boundary you changed. For example, carry a purchased upgrade across a scene transition, repeat a reward notification, or let a temporary stack expire and check the resulting stat.
