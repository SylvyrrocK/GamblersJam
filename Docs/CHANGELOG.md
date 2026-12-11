# Changelog

## Unreleased
- Pistol now automatically reloads after the last round, retains R for partial-magazine reloads, and cancels either reload when switching weapons.
- Added a second press of the slot spin button to stop the reel reveal immediately without changing the accepted wager.
- Replaced the hub stand-in with the shared Arena player prefab, enabled floor weapon controls, added live hub stats, and applied upcoming upgrades immediately without repeating health gains on scene transfer.
- Kept aiming, attacks, weapon switching, and reload available during the arena-clear pickup countdown.
- Added Phase 5: default short-range dagger, six-round pistol with manual R reload, seven-pellet shotgun, 1/2/3 switching, persistent partial magazines, ranged/charging enemies, five arenas, the Pit Boss, three additional merchant upgrades, five slot jackpot upgrades, and TMP weapon/boss HUD. Scripted Unity checks covered combat, enemy behavior, all campaign transitions, collected-only cash, and victory/death resets. Balance and presentation remain provisional.
- Added Phase 4 Overkill Slots with configurable odds and stake-inclusive cash returns, single-settlement wagers, reel reveal, TMP interface, and free continuation with no cash. Verified rules and the hub/merchant/arena flow in Unity Play Mode with no Console errors.
- Scaled the player and goons to 150%, set base combat movement to 90% of the base goon's speed, and added a three-second return to the casino after the last kill.
- Added a walkable casino hub, a merchant with rotating stat upgrades and a weapon upgrade, and a free exit to the next arena.
- Added a two-level Arena campaign, a wallet and health that carry across scene loads, and the Loaded Chamber upgrade reward.
- Added the initial combat prototype in `Assets/Scenes/Arena.unity` with its player, weapon, enemy, cash, run state, prefabs, and Editor builder.
- Fitted the player, goon, and projectile colliders to their sprites. A scripted Play Mode check passed for combat damage, the cash collection goal, restart, and defeat.
- Closed the gaps between the Arena rails and checked keyboard movement, mouse aiming, and held fire in Play Mode.
- Added Phase 0 project instructions, architecture proposal, design/economy/upgrade notes, scene plan, roadmap, and team workflow.
- Audited the starter project: Unity 6000.5.4f1, URP 2D; no game-specific scripts or playable loop found.
