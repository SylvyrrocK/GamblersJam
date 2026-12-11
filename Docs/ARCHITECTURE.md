# Architecture proposal

## Current foundation
Unity 6000.5.4f1, URP 2D, Input System 1.19.0, uGUI 2.5.0, TextMeshPro (via Unity UI), Test Framework 1.7.0, and Unity Pipeline. The prototype starts in `Assets/Scenes/Arena.unity`.

## Proposed runtime boundaries
- **Run state:** one authoritative run-scoped owner for level, wallet, player stats, modifiers, and outcome. Reset explicitly on new run; persist across arena/hub scene loads.
- **Combat:** player input/controller, weapon definitions, weapon firing, projectile behavior, health/damage contract, enemy behavior and spawning. Keep presentation out of rule decisions.
- **Progression:** wallet transaction API, stat/modifier application, level progression, and reward resolution. Purchases and bets validate then debit exactly once; outcomes apply exactly once.
- **Casino:** minigames implement a shared bet/result contract and request rewards through progression APIs. Animations never decide outcomes.
- **Presentation:** HUD, shop and game screens observe state/events and invoke validated actions; no currency/stat mutations in UI.
- **Static data:** ScriptableObjects for weapon, enemy, upgrade, reward table, and level tuning definitions; mutable run state remains runtime data.

## Shared contracts to agree before implementation
`IDamageable` is the combat damage contract. `RunWallet.TrySpend` validates a debit. `RunRewards` applies cash and upgrade rewards once per source. `CasinoRound.TryAccept` validates the game, funds, and payout capacity, selects one weighted outcome, and debits one stake. `TrySettle` routes its total return through `RunRewards` once, including a zero-return loss.

## Scene flow
The campaign reuses Arena for five configurations, with a casino visit after every clear. The run carries cash, health, upgrades, selected weapon, and partial magazines through these transfers. The fifth arena includes the Pit Boss. Restart after victory or defeat returns to a fresh Arena 1 with the dagger selected, a full pistol magazine, and no cash or upgrades.

## Phase 1 implementation
The arena loads the player, weapon, enemies, and pickups as scene objects. `ArenaLoop` owns arena state and its defeat count. `ArenaSpawner` applies the configured quota, pacing, and enemy stats. Defeating the final enemy starts a three-second countdown. The player can move, aim, attack, switch weapons, reload, and collect cash during the countdown. Incoming damage remains disabled after clear. Uncollected drops disappear when the casino loads. The final arena returns to the same hub and shows the completed run.

## Phase 2 implementation

`RunSession` owns the current in-memory run, including the arena index, health, wallet, rewards, and total defeats. It resets on entering Play Mode and on a campaign restart. A scene reload recreates the combat objects. The new `ArenaLoop` takes the pending run and applies its saved health and calculated stats. The campaign asset defines level settings and the optional reward granted on clear.

A cash pickup submits a unique source to `ArenaLoop.TryCollectCash`. A successful claim updates the wallet and the arena's remaining pickup count together. `RunRewards` tracks claimed sources and upgrade stacks for the current run. Unity's Inspector holds definitions. Acquired stacks and durations live in run memory.

## Phase 3 implementation

`ArenaCampaign.CasinoScenePath` selects the optional hub. `RunSession` records the originating arena's build index and hands a pending visit to `CasinoHubController` once. The hub checks interaction range, owns its visit's stock, and advances the run on exit. Opening a shop or slot modal blocks character movement and attacks. Opening the shop again during the same visit shows the same stock. On the floor the shared Arena character can move, aim, use all weapons, switch, and reload.

`MerchantCatalog` selects up to three distinct stat upgrades and adds the configured weapon upgrade. `MerchantStock` validates a listing and routes its purchase to `RunRewards.TryPurchaseUpgrade`. The reward service checks stack limits and the listing key before debiting the wallet. `CasinoHubView` displays the balance, effects, prices and availability with uGUI and TextMesh Pro.

## Phase 4 implementation

`CasinoGameDefinition` holds the stake, reveal duration, and weighted cash outcomes. `CasinoHubController.TrySpin` guards range/modal access through the open machine, rejects another wager during a reveal, and accepts and settles a `CasinoRound` synchronously before starting presentation. The same UI button invokes `TryStopReels` during the reveal, displaying the existing result immediately without another debit, roll, or grant. Stop remains available even if the accepted wager spent the last cash. Closing or reopening the overlay cannot replay a wager or lose an unpaid result. The round stays on the hub controller for its visit. A scene unload can discard its presentation because its wallet result is already settled.

`CasinoSlotsView` observes hub changes and invokes controller actions. It displays the authored odds, stake-inclusive returns, current balance, reel reveal, and final net change. The shop and slots are mutually exclusive modals. The exit remains free with no cash. Completed runs cannot place new wagers. Phase 5 adds eligible jackpot upgrades to the existing cash outcome. Persistent saving is outside this slice.

`Tools/BuildCasinoHub.cs` provides `AddSlots()` to extend an existing saved hub without rebuilding Arena or replacing existing UI. It preserves an existing machine and authored game data when invoked again.

## Phase 5 implementation

`WeaponDefinition` assets own weapon kinds and authored damage, attack cooldown, projectile speed/spread/count, melee reach/arc, magazine size, and reload duration. `WeaponController` retains its existing prefab/configuration fields for older builders and scenes. Its `TryFire` now returns success. Callers that ignore the return still work. With an arsenal assigned, each weapon has its own cooldown; switching cannot reset it. Only the pistol consumes magazine rounds. Its last shot starts an automatic reload; R also reloads a partial magazine. Attacks are rejected while reloading. Switching cancels either reload without refilling ammunition. A later fire attempt with an empty pistol starts a fresh reload. Reserve ammunition is unlimited in this prototype.

`RunSession` owns selected weapon index and per-definition magazine values. Scene reloads recreate local cooldowns and cancel unfinished reloads. New runs start with a dagger and three available weapon slots; weapon unlocking is not implemented. Run stat modifiers are resolved against the selected definition, so damage/fire-rate modifiers apply to melee as well as firearms. Fire rate, reach, reload speed, and pellet counts are capped to keep combinations bounded.

Melee uses a cached overlap buffer, a frontal arc, and one health application per target per swing. `Projectile.Launch` accepts an optional hostile flag, preserving existing callers. Player shots ignore players; hostile shots ignore enemies. Both stop at solid rails. Player damage is rejected outside active combat, including the three-second pickup countdown.

`ArenaLevel` adds a repeating enemy roster and optional final-spawn boss. `EnemyDefinition` selects a prefab and behavior/tuning. The existing `EnemyChaser.Initialize` accepts an optional definition and retains old callers. Gunners maintain distance and shoot; chargers stop, telegraph a committed direction, then dash; the boss alternates aimed fans with periodic radial volleys. All scheduled spawns, including the boss, count toward the clear quota. The arena cannot clear while a future spawn remains. `ArenaCombatView` observes weapon changes, boss spawning, and boss health using TMP text.

Eight merchant upgrades and the existing Loaded Chamber reward share `RunRewards`. Five jackpot upgrades live in the slot outcome's optional pool. An accepted round snapshots one eligible upgrade before debit, then settles cash and upgrade with separate reward keys before animation. Repeated settlement cannot replay either grant. If every pool upgrade is capped, the result returns cash only. Jackpot upgrades activate in the next arena, matching merchant purchases.

`BuildPhase5.Build()` extends existing saved assets and the Arena scene. Existing weapon data, first two arena tuning values, player/Barrel transforms, and asset GUIDs are preserved. `VerifyPhase5Rules.Run()` checks the configuration and run/reward boundaries in Edit Mode. Temporary Play Mode probes are removed after the checks.

## Shared character and hub stat preview

`Assets/Prefabs/Player/Player.prefab` owns the shared model, weapon rig, health, Rigidbody2D, collider, and player input/controller used by both Arena and CasinoHub. Scene overrides supply the camera, arena or hub controller, and spawn position. `BuildSharedPlayer.Build()` extracts the initial prefab from the authored Arena character, rewires the arena controller/spawner/HUD, and replaces the hub stand-in. Edit the prefab for model/weapon-rig changes intended for both scenes. Arena-only prefab overrides remain local to Arena.

`PlayerController` uses the arena's `CanMove`/`CanAttack` or the hub's control permissions. The hub bounds constrain the shared Rigidbody2D movement; the old direct movement path is retained only for an older scene without a shared character. Movement uses the same base speed and modifiers in both scenes. Closing a modal requires releasing held attack input before firing again, preventing a UI close click from becoming a shot.

The hub prepares the character using the upcoming arena index (or current index after the final arena). `WeaponController.ApplyRunStats` accepts an optional stat-arena index; original callers still resolve the current arena. Purchases and jackpot grants retain their next-arena activation contract, but the hub immediately previews and uses those stats without advancing the run or consuming temporary durations. `RefreshHubStats` changes live values without resetting magazines, cooldowns, or an active reload. Updated health is recorded after capacity changes, so entering the next arena cannot heal the same added capacity twice.

`ArenaCombatView` can display weapon state without a spawner or boss label, and optionally displays live health, movement, fire rate, reach, reload, projectile count, and projectile speed on the hub HUD. It still uses events rather than per-frame text rebuilding.

## Integration order
Agree contracts and run-state ownership → vertical combat slice → currency and clear condition → scene persistence → hub/merchant → one casino game → content and polish. See [SCENE_SETUP.md](SCENE_SETUP.md) for proposed scene boundaries.
