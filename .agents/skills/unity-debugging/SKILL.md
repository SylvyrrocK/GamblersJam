---
name: unity-debugging
description: Diagnose a reported Unity failure when the cause is unknown, such as a compiler error, missing Inspector reference, unexpected 2D collision, or broken scene transition.
---

# Unity debugging

Establish the smallest failing path from its scene, action, expected result, and observed result. Use the first relevant Console or Editor log error and its project stack frame when available. Select the evidence that can distinguish the likely causes.

- **Compilation.** Start with the first causal diagnostic. Check the named symbol, its assembly, and the resolved dependency in the [package lock](../../../Packages/packages-lock.json) before changing an API or dependency.
- **References and physics.** Follow the reference from the actual scene or prefab, including instance overrides. For a missed hit, inspect the 2D colliders, body, trigger mode, layer matrix, and callback used by that pair.
- **Transitions and duplicate actions.** Compare first entry with re-entry. Trace persistent objects and listener lifetimes across disable, unload, and reload. Use the [scene proposal](../../../Docs/SCENE_SETUP.md) for intent and the actual build profile and assets for wiring.

For a requested fix, correct the earliest demonstrated cause, rerun the original failure path, and remove temporary instrumentation. For a diagnosis based on static evidence, give the observation that would distinguish the leading explanation from its alternatives.
