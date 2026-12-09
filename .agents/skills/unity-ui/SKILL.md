---
name: unity-ui
description: Build or review a Unity screen when the task concerns HUD state, menu navigation, pause and focus, or shop, casino, and results controls.
---

# Unity UI

Locate the screen or prefab, its state source, and the action the player can take. The [scene plan](../../../Docs/SCENE_SETUP.md) describes intended screens. Inspect the assets for actual wiring. Extend the existing UI approach, using uGUI and TextMeshPro for new screens that follow the project defaults.

- **Opening and reopening.** Render current values on entry and subscribe while the view is active. Pair listener registration and removal so reopening handles each notification and click once.
- **Purchases and wagers.** Show the cost, effect, and availability. Send the request to the transaction owner, suppress duplicate submissions while pending, and display the accepted or rejected result. An empty wallet must leave the route to the next arena available.
- **Input.** Exercise pointer and navigation input supported by the screen's [action map](../../../Assets/Settings/InputSystem_Actions.inputactions). For a pause or modal change, close and reopen the screen, then verify gameplay input and focus after returning to play.
