---
name: code-review
description: Review a proposed House of Overkill code or Unity asset change for actionable regressions, integration defects, and missing verification.
---

# Review a project change

Identify the requested diff or set of files. Read the changed behavior in context, its callers, and any scenes or prefabs that serialize the affected members. Use the [architecture proposal](../../../Docs/ARCHITECTURE.md) to understand intended ownership. Ground findings in the behavior of the actual change.

- For a serialized field rename or asset move, follow existing values, overrides, and GUID references through the change. A compiling script can still open with an unassigned Inspector reference.
- For a changed transaction, listener, or scene transition, identify the concrete input or lifetime that can produce a double grant, lost state, or softlock. Check a stacking or hot-path change against a reachable loadout or spawn count.
- Lead with actionable findings in severity order. Give a file and line, triggering conditions, and player or developer impact. Keep questions and checks that need Unity separate. If the review finds no actionable defects, say so and identify any material verification gap.
