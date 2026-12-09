---
name: unity-gameplay
description: Implement or review player control, weapons, projectiles, health, enemies, combat and physics in House of Overkill.
---
# Unity gameplay workflow
1. Read root `AGENTS.md` and `Docs/ARCHITECTURE.md`; inspect existing gameplay components first.
2. Separate input, weapon configuration, firing, projectile behavior, and damage application. Use configurable data and a shared damage contract when needed.
3. Keep changes scoped; document Inspector wiring and scene/prefab setup without claiming it was performed.
4. Check null references, event lifetimes, physics layers, and repeated-spawn performance.
5. Report files, setup, manual test steps, and whether Unity compilation/play mode was verified.
