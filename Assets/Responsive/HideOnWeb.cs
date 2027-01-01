using UnityEngine;

/// <summary>
/// Hides an object in the web version. Used by the exit button: a game cannot close the browser tab it runs in.
/// </summary>
public class HideOnWeb : MonoBehaviour {
    private void Awake() {
        if (Application.platform == RuntimePlatform.WebGLPlayer) {
            gameObject.SetActive(false);
        }
    }
}
