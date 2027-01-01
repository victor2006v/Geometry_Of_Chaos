using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class StatisticsScene : MonoBehaviour
{
    [SerializeField]
    AudioClip menuSFX, cancelSFX;

    [SerializeField] private GameObject firstToSelect;

    private const float IgnoreTouchTime = 1f;

    public void OnEnable()
    {
        EventSystem.current.SetSelectedGameObject(firstToSelect);
        BGMusicController.instance.GetComponent<AudioSource>().clip = menuSFX;
        BGMusicController.instance.GetComponent<AudioSource>().pitch = 1;
        BGMusicController.instance.GetComponent<AudioSource>().Play();
    }
    public void ReturnToMenu()
    {
        // This button appears where the drop button was, so a last tap of the game must not skip the results.
        if (TouchMode.Active && Time.timeSinceLevelLoad < IgnoreTouchTime)
        {
            return;
        }
        SoundFXManager.instance.PlaySoundFXClip(cancelSFX, transform, 1f, false);
        SceneManager.LoadScene(0);
    }
}
