# House of Overkill

This is a Unity 2D game jam project. Favor a small playable change that delivers the requested player experience. Review the project foundation before starting Phase 1 gameplay. The [roadmap](Docs/ROADMAP.md) defines the first playable slice.

## Before changing a feature

- Read the relevant [design](Docs/GAME_DESIGN.md), [architecture](Docs/ARCHITECTURE.md), or [scene setup](Docs/SCENE_SETUP.md) page. Trace the existing entry point and inspect its callers, assets, and Inspector references. Several docs describe proposals. Confirm what actually exists in the checkout.
- Extend the existing system. Explain shared interface changes and their impact on callers. Update the architecture or [team workflow](Docs/TEAM_WORKFLOW.md) when a contract or its ownership changes.
- Preserve unrelated edits and Unity asset GUIDs. Keep each asset and its `.meta` together during moves and renames. Committing, pushing, switching branches, and discarding uncommitted work each require explicit permission.

## Implementation conventions

- Prefer small components and Inspector-configurable data. Use PascalCase for types and public members, camelCase for private fields and locals, and `[SerializeField] private` for Inspector fields. Add Inspector attributes where they help the person tuning the game.
- Store static definitions in ScriptableObjects and mutable values on the runtime owner. Keep gameplay decisions independent of presentation. Use composition and events where they decouple consumers, and pair subscriptions with the matching lifetime.
- Cache component references used in hot paths. Avoid per-frame allocations and repeated scene searches. Use the installed Input System and TextMeshPro for UI text.
- Adding a package, framework, or ECS/DOTS requires a clear need and approval.

## Verification and handoff

Use the editor version in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt). Check compilation after C# changes. Run relevant existing tests and exercise the changed player interaction in Play Mode when available. For a configuration or documentation change, validate the affected files and references directly.

Report the outcome, changed files, Inspector or scene setup, test steps and results, assumptions, and known limitations as applicable. Distinguish inspected serialization from wiring verified in Unity. If an editor check could not run, identify the outstanding check and how to perform it.
