---
name: unity-ui
description: Implement or review menus, HUDs, shop screens, casino interfaces, pause and results UI.
---
# Unity UI workflow
1. Read `AGENTS.md`, `Docs/ARCHITECTURE.md`, and `Docs/SCENE_SETUP.md`.
2. Inspect the project's existing UI approach; use installed uGUI and TextMeshPro unless the project already establishes another choice.
3. Keep presentation separate from game state. Invoke validated actions and observe state/events; UI must not mutate wallet/stats directly.
4. Show costs/effects and disable unavailable actions; prevent duplicate submissions.
5. Document scene/Inspector references and manual checks; do not claim wiring was done without Unity verification.
