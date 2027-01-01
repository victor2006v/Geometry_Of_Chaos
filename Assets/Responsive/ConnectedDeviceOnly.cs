using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Hides the button that opens a rebinding menu on phones and tablets without that device,
/// where the menu would wait forever for a key that cannot be pressed.
/// </summary>
public class ConnectedDeviceOnly : MonoBehaviour {
    [SerializeField] private GameObject keyboardButton, gamepadButton;

    private void Update() {
        if (!Application.isMobilePlatform) {
            return;
        }
        // Android reports a keyboard even if there is none, so on mobile its menu is never offered.
        keyboardButton.SetActive(false);
        gamepadButton.SetActive(Gamepad.current != null);
    }
}
