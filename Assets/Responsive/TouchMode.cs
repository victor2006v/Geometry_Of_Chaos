using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Tells whether the player is using the touch screen, so the on-screen buttons only appear when they are needed.
/// Phones and tablets start in touch mode. Playing with a keyboard or gamepad leaves it; touching the screen returns to it.
/// </summary>
public static class TouchMode {
    private const float StickThreshold = 0.5f;
    private const int MobileFrameRate = 60; // Unity runs phones at 30 fps by default.

    public static bool Active { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize() {
        Active = Application.isMobilePlatform;
        if (Application.isMobilePlatform) {
            Application.targetFrameRate = MobileFrameRate;
        }
        InputSystem.onAfterUpdate -= DetectDevice;
        InputSystem.onAfterUpdate += DetectDevice;
    }

    private static void DetectDevice() {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) {
            Active = true;
        } else if (KeyboardUsed() || GamepadUsed()) {
            Active = false;
        }
    }

    private static bool KeyboardUsed() {
        Keyboard keyboard = Keyboard.current;
        // The back button of Android arrives as Escape, and it does not mean there is a keyboard.
        return keyboard != null && keyboard.anyKey.wasPressedThisFrame && !keyboard.escapeKey.isPressed;
    }

    private static bool GamepadUsed() {
        Gamepad gamepad = Gamepad.current;
        return gamepad != null && (
            gamepad.leftStick.ReadValue().magnitude > StickThreshold ||
            gamepad.dpad.ReadValue() != Vector2.zero ||
            gamepad.buttonSouth.wasPressedThisFrame || gamepad.buttonEast.wasPressedThisFrame ||
            gamepad.buttonWest.wasPressedThisFrame || gamepad.buttonNorth.wasPressedThisFrame ||
            gamepad.leftShoulder.wasPressedThisFrame || gamepad.rightShoulder.wasPressedThisFrame);
    }
}
