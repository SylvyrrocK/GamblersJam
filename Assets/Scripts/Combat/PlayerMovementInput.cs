using UnityEngine.InputSystem;

internal static class PlayerMovementInput
{
    public static InputAction Create()
    {
        var action = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");
        action.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        action.AddBinding("<Gamepad>/leftStick");
        return action;
    }
}
