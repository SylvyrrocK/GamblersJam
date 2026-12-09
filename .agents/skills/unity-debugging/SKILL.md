---
name: unity-debugging
description: Diagnose Unity compile, runtime, scene-transition, physics, or integration faults in this project.
---
# Debugging workflow
1. Read `AGENTS.md` and relevant architecture docs; reproduce and inspect the smallest failing path.
2. Check Unity Console and relevant serialized references, layers, event subscriptions, and state transitions.
3. Fix the cause with a focused change. Do not leave diagnostic code or unrelated edits.
4. Verify the affected path in Unity when available; distinguish verified behavior from static inspection.
5. Report reproduction, fix, verification, and remaining uncertainty.
