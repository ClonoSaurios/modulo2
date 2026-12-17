using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class StringGetBinding : StringComponent
{
    [SerializeField]
    InputActionReference InputactionReference;

    public override string GetStringVariable()
    {
        string binding = "["+ InputactionReference.action.GetBindingDisplayString() + "]";
        return binding;
    }
}
