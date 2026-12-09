---
name: code-review
description: Review House of Overkill code changes for correctness, integration risks and jam-appropriate scope.
---
# Code review workflow
1. Read `AGENTS.md` and relevant architecture/feature docs; inspect the diff and callers.
2. Prioritize concrete defects: null references, duplicate transactions/rewards, state reset/transition bugs, event leaks, stacking errors, softlocks, and avoidable hot-path allocations.
3. Check that public contracts and serialized references remain compatible and that Unity assets retain metadata.
4. Report findings by severity with file/line references; distinguish confirmed issues from questions. Avoid speculative redesign.
