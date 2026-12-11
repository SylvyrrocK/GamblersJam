# Scene setup proposal

## Current scenes
- `Assets/Scenes/SampleScene.unity` — Unity starter scene; not yet a game arena.
- `Assets/Settings/Scenes/URP2DSceneTemplate.unity` — URP 2D template.
- `Assets/Scenes/Arena.unity` — combat prototype and first scene in Build Settings. Created with `Tools/BuildArena.cs`.
- `Assets/Scenes/CasinoHub.unity` — walkable intermission with a merchant and an arena exit. Created with `Tools/BuildCasinoHub.cs`.

The starter/template scenes are not wired for gameplay. Preserve all existing GUIDs and `.meta` files.

`Arena` contains a fixed camera, floor and rails, player, arena controller, and enemy spawner. In the Inspector, **Arena Run → Campaign** references `Assets/Data/Progression/PrototypeCampaign.asset`. Its five entries define names, enemy quotas and tuning, cash per enemy, and optional clear upgrade. Enemy, projectile, and pickup prefabs serve the reusable arenas.

Open `Arena` and enter Play Mode. Press Space, Enter, or the start button. Move with WASD, aim with the mouse, and hold the left button to fire. The last kill gives you three seconds to collect cash before teleporting to the casino. Walk to the merchant and press E to open the shop. Escape or **Back to Floor** closes it. Walk to the exit and press E to continue for free. After the final clear, the casino exit starts a fresh run. The defeat screen also offers a restart.

In the hub Inspector, **Casino Hub → Catalog** references `Assets/Data/Casino/MerchantCatalog.asset`. Edit that catalog for prices and which upgrades can appear. The campaign's **Casino Scene Path** must match the enabled hub scene in Build Settings.

## Overkill Slots

The saved hub includes **Overkill Slots** between the merchant and exit. Walk nearby and press E or the **Play Slots** button. Press **Spin** for a $5 wager. While reels animate the same button reads **Stop Reels**; pressing it reveals the existing result immediately. It never places another bet or changes the outcome. Escape or **Back to Floor** closes the machine, including during its reveal. The accepted result is already settled and reopening shows the same round. The machine is unavailable after the final arena; the exit restarts that completed run.

On **Casino Hub**, `Slot Machine` references the station and `Slot Game` references `Assets/Data/Casino/OverkillSlots.asset`. Edit the asset's stake, reveal seconds, or outcome weights and total cash returns in the Inspector. Returns include the stake. No currency is automatically collected from arenas.

**Casino HUD → Slots Overlay → Slots Panel** holds TMP text, the reel window, paytable, Spin, and Close Slots. `CasinoSlotsView` on Casino HUD binds those references and the footer's Open Slots button. Change TMP font sizes/colors and Rect Transforms here. The overlay is inactive at rest; temporarily enable it in Edit Mode for layout work, then disable it and save. Display names, odds, and result text are populated at runtime.

`BuildCasinoHub.AddSlots()` adds the machine to a saved existing hub once, preserving existing objects, asset tuning, and Arena edits. It can be invoked through Pipeline with `unity command script run --file Tools/BuildCasinoHub.cs --entry BuildCasinoHub.AddSlots`.

## Phase 5 weapons and campaign

The existing Arena scene now has the complete five-level prototype campaign and three weapon slots. Start with Space/Enter or the start button. Hold left mouse to attack toward the pointer. **1** selects the default dagger, **2** the pistol, and **3** the shotgun. The pistol holds six rounds and automatically starts reloading after its last shot. **R** reloads a partial magazine early. Switching weapons cancels either reload and preserves the magazine; attempting to fire an empty pistol starts a fresh reload. The shotgun uses seven pellets and a slow attack cooldown with no magazine in this prototype.

On **Player → Weapon Controller**, Arsenal references `Assets/Data/Combat/Dagger.asset`, `Pistol.asset`, and `Shotgun.asset`. Select those assets to edit damage, cooldown, reach, spread, pellet count, chamber size, and reload duration. The pistol asset is initially seeded from the existing Arena projectile speed. Further weapon tuning belongs on these definitions. The original Barrel position and player transform remain intact. Dagger Blade and Dagger Sweep provide a minimal melee visual; the Barrel is shown for firearms.

**Combat HUD → Weapon Status / Weapon Controls / Boss Health** are TMP UI elements that can be resized and styled in the Inspector. The original Arena status/results remain IMGUI until a later UI pass. `ArenaCombatView` references Weapon Controller and Enemy Spawner. The boss-health label appears when the boss spawns and updates through health events.

Edit `Assets/Data/Progression/PrototypeCampaign.asset` for the five arenas. Each level has an Enemy Roster cycled across its quota. The final level's Boss replaces its last normal spawn and counts toward that same quota. `Assets/Data/Combat` also contains the Goon, Gunner, Charger, and Pit Boss definitions. Gunners use ranged attacks. Chargers flash white, stop to telegraph their direction, and dash along it. The Pit Boss fires aimed fans and radial volleys. Their prefabs remain in `Assets/Prefabs/Combat` with fitted colliders; the boss is larger than regular enemies.

New standard and jackpot upgrade assets are in `Assets/Data/Casino`. Merchant Catalog includes the new offers. Overkill Slots' jackpot outcome references five eligible upgrade definitions. The result screen explains the cash-only fallback after all five are owned.

`unity command script run --file Tools/BuildPhase5.cs --entry BuildPhase5.Build` installs the content into saved scenes without rebuilding Arena. Re-running preserves existing weapon definitions and campaign configuration. `unity command script run --file Tools/VerifyPhase5Rules.cs --entry VerifyPhase5Rules.Run` runs the configuration, inventory, and jackpot checks in Edit Mode. Do not run `BuildArena.Build()` over an authored Arena; it recreates the scene.

Manual checks: use each weapon, empty the pistol, reload with R, cancel a reload by switching, and verify ammo/selection on the hub round trip. Fight a gunner and dodge a charger's committed dash. Clear all five arenas, defeat the boss, and check restart after victory and death. Confirm that uncollected cash stays behind. The scripted implementation check covered these transitions and combat rules; ordinary difficulty and readability still need human playtesting.

## Shared character in Arena and CasinoHub

Both saved scenes now instantiate `Assets/Prefabs/Player/Player.prefab`. Edit that prefab to change the model, collider, or weapon rig in both locations. Camera, arena/hub controller, and spawn position are scene-specific overrides. Scene-only overrides will not automatically change the other scene. The authored Arena scale and Barrel position were preserved when creating the prefab.

On the hub floor, use the same WASD, pointer aim, left-mouse attack, 1/2/3 weapon selection, and R reload controls as Arena. Shared movement speed includes purchased upgrades. Partial magazines persist through entry, hub firing/reload, and exit. Shops and slots block movement and attacks until closed. Release an attack held while closing a menu before firing again.

Purchases and slot upgrades affect the hub character immediately using the next arena's stats. **Casino HUD → Player Weapon HUD → Weapon Status / Player Stats** displays the effects. Health capacity increases fill only the new slots and are not healed again on the arena transition. Previewing a temporary effect in the hub does not consume an arena of its duration.

During the arena's three-second pickup countdown, movement, pointer aiming, attacking, switching, and reloading remain available. Incoming damage remains disabled and uncollected cash stays behind.

`unity command script run --file Tools/BuildSharedPlayer.cs --entry BuildSharedPlayer.Build` installs or rebinds the shared prefab and hub HUD into saved scenes. A hub opened directly without an incoming run permits walking; start a run through its exit before using its run weapons, merchant, and slots.

Verified in Unity: post-clear mouse direction changes and shots, hub movement/all weapon types/reload, E merchant interaction, immediate damage/health/movement/reload/reach changes, jackpot projectiles, early reel stop without replay, stop after spending the last cash, modal close-click suppression, and a $0 exit preserving the partial magazine and wounded upgraded health.

## Proposed scenes
- `MainMenu`: start run and exit.
- `Arena`: reusable combat room; level configuration chooses difficulty/spawns.
- `Results`: victory/death summary and restart.

Keep scenes minimal and avoid editing the same scene concurrently. Choose a single run-state bootstrap/persistence strategy before adding transitions. Use build settings/Build Profiles to register actual scenes when created. Configure input through the installed Input System, and use TextMeshPro for text. Inspector references must be assigned and verified in Unity; documentation alone does not wire them.
