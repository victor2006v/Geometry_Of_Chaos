using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// On-screen button of the game. It reacts when the finger lands, not when it lifts like a normal Button.
/// </summary>
public class TouchButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler {
    [SerializeField] private TouchAction action;
    [Tooltip("Pressed when a finger slides onto it from another button. Meant for the movement buttons.")]
    [SerializeField] private bool acceptsSliding;
    [SerializeField] private Image background;
    [SerializeField] private Color pressedColor = Color.gray;

    private Color normalColor;
    private bool isPressed;

    private void Awake() {
        normalColor = background.color;
    }

    private void OnDisable() {
        Release();
    }

    public void OnPointerDown(PointerEventData eventData) {
        Press();
    }

    public void OnPointerUp(PointerEventData eventData) {
        Release();
    }

    public void OnPointerEnter(PointerEventData eventData) {
        // A mouse can enter without pressing; a finger cannot.
        bool isFinger = eventData is ExtendedPointerEventData { pointerType: UIPointerType.Touch };
        if (acceptsSliding && isFinger) {
            Press();
        }
    }

    public void OnPointerExit(PointerEventData eventData) {
        Release();
    }

    private void Press() {
        if (isPressed) {
            return;
        }
        isPressed = true;
        background.color = pressedColor;
        TouchControls.Press(action);
    }

    private void Release() {
        if (!isPressed) {
            return;
        }
        isPressed = false;
        background.color = normalColor;
        TouchControls.Release(action);
    }
}
