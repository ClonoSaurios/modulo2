using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class OnButtonRelease : MonoBehaviour
{
    [SerializeField]
    InputActionReference inputAction;

    void Update()
    {
        inputAction.action.Enable();
        if (inputAction.action.WasReleasedThisFrame())
        {
            Debug.Log("RELEASED!");
        }

        Debug.Log("Released");
    }


}
