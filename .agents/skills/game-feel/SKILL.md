---
name: game-feel
description: Tune feedback for a confirmed combat hit or casino result when the requested change concerns impact timing, camera motion, VFX, audio, or jackpot reveals.
---

# Game feel

Identify the moment the player should recognize and the event that confirms it, such as a hit accepted by health or a wager resolved by the game. Choose timing, amplitude, color, or sound to convey its importance within the [design pillars](../../../Docs/GAME_DESIGN.md).

- Drive a flash, shake, sound, or reveal from the confirmed outcome. Damage and rewards resolve independently of presentation. Skipping a reveal or interrupting an effect must preserve the same result.
- Make the primary intensity and duration adjustable. Check overlap. A burst of impacts should still leave incoming attacks and the aiming point legible.
- Compare an ordinary event with the loudest event affected by the change in Play Mode. For effects that accumulate, inspect peak simultaneous particles, sounds, or shakes in a representative burst on the relevant Windows or WebGL target. Record what you observed and which assets or wiring are still needed to judge it.
