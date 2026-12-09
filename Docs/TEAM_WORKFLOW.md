# Team workflow

## Ownership proposal
- Combat: player, weapons, projectiles, health/damage.
- Enemies/levels: enemy behavior, spawning, arenas, bosses.
- Roguelike/economy: run state, wallet, stats, upgrades, rewards, progression.
- Casino/UI: minigame implementation and UI integration, coordinated against shared contracts.

For a small team, combine roles to match people available. Assign one owner for shared contracts and scene integration. Parallelize only independent files/features after interfaces are agreed.

## Integration
Use feature branches if the team workflow supports them. Preserve `.meta` files and commit Unity text assets. Avoid simultaneous edits to the same scene/prefab; communicate ownership before integration. Review changes and resolve conflicts in Unity where serialized asset context matters.

## Source control
Track `Assets/`, `Packages/`, `ProjectSettings/`, documentation, `.gitignore`, and `.meta` files. Do not track `Library/`, `Temp/`, `Logs/`, `Obj/`, or generated build output. Never commit or push without explicit authorization from the project owner.
