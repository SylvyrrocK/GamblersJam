# Team workflow

## Ownership proposal
- Combat: player, weapons, projectiles, health/damage.
- Enemies/levels: enemy behavior, spawning, arenas, bosses.
- Roguelike/economy: run state, wallet, stats, upgrades, rewards, progression.
- Casino/UI: minigame implementation and UI integration, coordinated against shared contracts.

For a small team, combine roles to match people available. Assign one owner for shared contracts and scene integration. Parallelize only independent files/features after interfaces are agreed.

## Delegating work in Codex

The [project skills](../.agents/skills) can be used in the main chat or by a delegated agent. Mention a skill directly when useful, for example `$casino-minigames` to trace a wager from acceptance through payout.

| Project agent | Example assignment | Expected handoff |
| --- | --- | --- |
| [unity_integrator](../.codex/agents/unity_integrator.toml) | Connect an existing component to the assigned prefab or scene and verify the interaction. | Changed assets and references, Play Mode result, and any remaining Inspector work. |
| [balance_analyst](../.codex/agents/balance_analyst.toml) | Compare a proposed wager table with a guaranteed shop upgrade. | Calculations with units and assumptions, downside and upside, and the playtest that would settle an open question. |
| [project_reviewer](../.codex/agents/project_reviewer.toml) | Review the Phase 0 foundation for readiness, or review a specific change for regressions. | Prioritized findings with file evidence and outstanding verification. |

For example, ask “Use the project_reviewer agent to review Phase 0 against the roadmap.” For implementation, name the scene or prefab the integrator owns. The analyst and reviewer return findings to the main chat. The main chat coordinates edits when tasks touch the same serialized asset or contract.

## Integration
Use feature branches if the team workflow supports them. Preserve `.meta` files and commit Unity text assets. Avoid simultaneous edits to the same scene/prefab; communicate ownership before integration. Review changes and resolve conflicts in Unity where serialized asset context matters.

## Source control
Track `Assets/`, `Packages/`, `ProjectSettings/`, documentation, `.gitignore`, and `.meta` files. Do not track `Library/`, `Temp/`, `Logs/`, `Obj/`, or generated build output. Never commit or push without explicit authorization from the project owner.
