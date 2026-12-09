# Scene setup proposal

## Current scenes
- `Assets/Scenes/SampleScene.unity` — Unity starter scene; not yet a game arena.
- `Assets/Settings/Scenes/URP2DSceneTemplate.unity` — URP 2D template.

Do not claim these scenes are wired for gameplay. Preserve their GUIDs and `.meta` files.

## Proposed scenes
- `MainMenu`: start run and exit.
- `Arena`: reusable combat room; level configuration chooses difficulty/spawns.
- `Casino`: hub, merchant, minigame interaction.
- `Results`: victory/death summary and restart.

Keep scenes minimal and avoid editing the same scene concurrently. Choose a single run-state bootstrap/persistence strategy before adding transitions. Use build settings/Build Profiles to register actual scenes when created. Configure input through the installed Input System, and use TextMeshPro for text. Inspector references must be assigned and verified in Unity; documentation alone does not wire them.
