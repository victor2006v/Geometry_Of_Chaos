using System;
using UnityEngine;

public enum TouchAction { Left, Right, Down, RotateLeft, RotateRight, HardDrop, Hold }

/// <summary>State of the on-screen buttons. Piece reads it together with the keyboard and gamepad actions.</summary>
public class TouchControls : MonoBehaviour {
    private static readonly int ActionCount = Enum.GetValues(typeof(TouchAction)).Length;
    private static readonly int[] fingers = new int[ActionCount];
    private static readonly bool[] presses = new bool[ActionCount];

    [Tooltip("Contains every on-screen button. It is hidden while a keyboard or gamepad is being used.")]
    [SerializeField] private GameObject buttons;

    /// <summary>True while the button is held. A tap shorter than a frame also counts once.</summary>
    public static bool IsHeld(TouchAction action) {
        return WasPressed(action) || fingers[(int)action] > 0;
    }

    /// <summary>True once for every press.</summary>
    public static bool WasPressed(TouchAction action) {
        bool pressed = presses[(int)action];
        presses[(int)action] = false;
        return pressed;
    }

    public static void Press(TouchAction action) {
        fingers[(int)action]++;
        presses[(int)action] = true;
    }

    public static void Release(TouchAction action) {
        fingers[(int)action] = Mathf.Max(0, fingers[(int)action] - 1);
    }

    private void Awake() {
        Array.Clear(fingers, 0, ActionCount);
        Array.Clear(presses, 0, ActionCount);
        buttons.SetActive(TouchMode.Active);
    }

    private void Update() {
        if (buttons.activeSelf != TouchMode.Active) {
            buttons.SetActive(TouchMode.Active);
        }
    }
}
