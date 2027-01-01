using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class OnEnableSelect : MonoBehaviour
{
    [SerializeField] GameObject objectToSelect;
    private void OnEnable()
    {
        EventSystem.current.SetSelectedGameObject(objectToSelect);
    }
    private void Update(){
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame){
            EventSystem.current.SetSelectedGameObject(objectToSelect);
        }
    }
    
}
