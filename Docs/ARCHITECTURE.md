# Architecture proposal

## Current foundation
Unity 6000.5.4f1, URP 2D, Input System 1.19.0, uGUI 2.5.0, TextMeshPro (via Unity UI), Test Framework 1.7.0. Unity Pipeline 1.0.1 is present. `Assets/` currently has only the default `SampleScene` and URP settings; no gameplay code or authored game scenes were found.

## Proposed runtime boundaries
- **Run state:** one authoritative run-scoped owner for level, wallet, player stats, modifiers, and outcome. Reset explicitly on new run; persist across arena/hub scene loads.
- **Combat:** player input/controller, weapon definitions, weapon firing, projectile behavior, health/damage contract, enemy behavior and spawning. Keep presentation out of rule decisions.
- **Progression:** wallet transaction API, stat/modifier application, level progression, and reward resolution. Purchases and bets validate then debit exactly once; outcomes apply exactly once.
- **Casino:** minigames implement a shared bet/result contract and request rewards through progression APIs. Animations never decide outcomes.
- **Presentation:** HUD, shop and game screens observe state/events and invoke validated actions; no currency/stat mutations in UI.
- **Static data:** ScriptableObjects for weapon, enemy, upgrade, reward table, and level tuning definitions; mutable run state remains runtime data.

## Shared contracts to agree before implementation
Names are conceptual, not existing code: `IDamageable` (apply a damage request), wallet transaction operations (try debit / credit), reward resolver (apply a typed reward once), and casino game lifecycle (validate/start/resolve a bet once). Keep the first implementation concrete and small; introduce interfaces only where a second consumer/implementation needs them.

## Scene flow
Menu → Arena → Casino → Arena; death/victory → Results → new run. A run-state owner survives scene transitions (initially a `DontDestroyOnLoad` object or a bootstrap scene, to be selected before Phase 2). Avoid duplicating persistent state in scenes.

## Integration order
Agree contracts and run-state ownership → vertical combat slice → currency and clear condition → scene persistence → hub/merchant → one casino game → content and polish. See [SCENE_SETUP.md](SCENE_SETUP.md) for proposed scene boundaries.
