# House of Overkill project rules

## Scope and workflow
- Read this file and the relevant `Docs/` pages before implementing a feature.
- Inspect existing code and assets first. Extend existing systems; keep changes focused and preserve unrelated work.
- Prioritize a playable, exaggerated game jam build over framework work. Prefer small components and Inspector-configurable data.
- Do not silently change shared interfaces or add third-party packages. Explain assumptions and limitations.
- Preserve Unity `.meta` files. Never commit, push, switch branches, or discard uncommitted work without explicit permission.
- Update architecture or workflow docs when shared contracts or ownership change.

## C# and Unity
- Use PascalCase for types and public members; camelCase for private fields and locals.
- Prefer `[SerializeField] private` fields and useful Inspector attributes over public mutable fields.
- Use ScriptableObjects for static definitions; keep run-time mutable state elsewhere.
- Prefer composition and events for genuinely decoupled systems; unsubscribe from events.
- Cache component/object references. Avoid per-frame allocations and repeated scene searches.
- Use the Input System already installed. Use TextMeshPro for UI text.
- Keep gameplay rules independent from presentation where practical. Do not fabricate Inspector or scene wiring.
- Do not add frameworks, ECS/DOTS, or packages without a clear need and approval.

## Feature handoff
Report the summary, changed files, Inspector/scene setup, test steps, known limitations, and compilation/test status. If Unity could not be run, say that verification remains outstanding. Do not start Phase 1 gameplay until the project foundation is reviewed.
