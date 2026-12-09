---
name: game-feel
description: Improve readable, exaggerated combat feedback, impacts, camera response, effects and jackpot presentation.
---
# Game feel workflow
1. Read `AGENTS.md` and the design pillars in `Docs/GAME_DESIGN.md`.
2. Preserve gameplay readability while exaggerating scale, timing, audio/visual response, and reward feedback.
3. Trigger presentation from gameplay events; effects must not alter reward or damage resolution accidentally.
4. Keep effects configurable and mindful of projectile/particle counts, Windows and WebGL limits.
5. Describe required assets and scene setup; verify in play mode when possible.
