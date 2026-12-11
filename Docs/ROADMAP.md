# Roadmap

## Phase 0 — Foundation (complete)
Audit project; establish instructions, documentation, proposed contracts, folder and team workflow. Initial Git baseline: `4a21eed` (`Initial project setup`).

## Phase 1 — Combat prototype (complete)
Movement, mouse aiming, one weapon/projectile, health and damage, one enemy, spawning, currency drops, and arena clear. Deliver one playable arena.

The Arena scene has movement, aiming, continuous fire, health, a chasing enemy, an eight-enemy quota, cash pickups, victory, defeat, and restart. Unity Play Mode checks covered keyboard movement and start/restart, mouse aiming and held fire, wall collisions, contact and projectile damage, eight kills, $40 collected, victory, and defeat. The input check used virtual keyboard and mouse devices.

## Phase 2 — Roguelike foundation (complete)
Run state, scene flow, wallet, stats/modifiers, upgrade definitions, reward resolver, and level progression. Deliver multiple arenas with persistent state.

The two-level prototype reloads the Arena scene with a new level configuration and carries the current run's cash, health, and upgrades forward. A scripted Unity Play Mode check cleared both levels, verified the upgrade and its temporary modifier, then verified victory, restart, and defeat.

## Phase 3 — Casino hub (complete)
Hub, player interaction, merchant, purchases, currency display, and return portal. Deliver arena → hub → upgraded arena.

Unity Play Mode verified the transfer with $40, hub movement and interaction, a $35 merchant purchase, duplicate and unaffordable purchase rejection, and the free exit into Arena 2 with the new upgrade.

## Phase 4 — Gambling (complete)
Shared minigame lifecycle and one configured gambling game integrated with wallet/reward handling. Add other games only after the loop works.

Overkill Slots is wired into the existing casino hub with a configurable $5 stake and weighted cash returns. Deterministic Editor checks covered all 100 weighted tickets, debit/settlement, repeated settlement, losses, invalid/zero/unaffordable wagers, and payout overflow. Unity Play Mode verified E interaction, modal movement, a raycast UI click, reveal and close/reopen without repeated payment, Escape, merchant purchase, and a $0 exit to Arena 2 with the purchased upgrade and saved weapon tuning. Console and compilation reported no errors. Balance remains provisional.

## Phase 5 — Content (complete prototype)
More weapons, enemies, upgrades, difficulty curve, boss, and optional lava. Reach the MVP target in `GAME_DESIGN.md`.

The dagger is the starting weapon. Pistol has six rounds and R reload. Shotgun fires seven spread pellets with a slower cooldown. All three are available on 1/2/3. Weapon definitions, reload state, cooldowns, run inventory, and TMP weapon/boss displays are integrated. Three regular enemy types (goon, gunner, charger), five arenas, the Pit Boss, eight standard merchant upgrades, and five jackpot upgrades are configured. Lava remains optional and was not needed for this slice.

Rules checks passed for references, magazine transfer, distinct capped jackpot grants, fallback cash, delayed activation, and stacking. Scripted Unity Play Mode checks passed for weapon input/hits/reload/spread, enemy behavior and projectile rules, all 59 scheduled enemies across five arenas, boss attacks/HUD, hub transfers, collected-only cash, and victory/death restart. Existing player/Barrel tuning was preserved. These checks verify functionality; difficulty, audio, art, and game feel still need a normal playthrough and Phase 6 work.

## Phase 6 — Polish and delivery
Audio, VFX, hit feedback, menus/results, bug fixes, performance review, and Windows/WebGL builds.

## Immediate next step
Start Phase 6 with a full human playthrough and fix the largest readability or pacing problems, then add combat feedback, audio, consistent menus/results, and delivery builds.
