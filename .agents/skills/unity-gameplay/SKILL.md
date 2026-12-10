---
name: unity-gameplay
description: Implement or assess arena combat when a change affects movement, aiming, firing, hit detection, enemies, spawning, or arena clear conditions.
---

# Arena combat

Trace the interaction from input or spawn trigger to the component that owns the outcome. The damage and spawning boundaries in the [architecture proposal](../../../Docs/ARCHITECTURE.md) are starting points. Check existing scripts and prefabs before selecting an API.

- **Movement and aim.** Inspect the [input actions](../../../Assets/Settings/InputSystem_Actions.inputactions). The starter `Player/Look` mouse binding supplies pointer delta. Cursor aiming needs a screen position projected onto the arena plane. Stick aiming supplies a direction.
- **Firing and hits.** Keep authored weapon tuning on the definition and mutable cooldowns on the firing instance. Trace a hit through the 2D layer, collider, target owner, and damage call. Account for multiple colliders and the weapon's intended piercing or repeat-hit behavior.
- **Verification.** Exercise the changed interaction in Play Mode when available. For sustained fire, check projectile cleanup and repeated hits. For arena clear, check both the last live enemy while a spawn is pending and the final defeat after spawning finishes.
