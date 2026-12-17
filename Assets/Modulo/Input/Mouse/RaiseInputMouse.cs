using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class RaiseInputMouse : Modulo
{
    Mouse currentMouse;

    [SerializeField]
    MouseButton mouseButtonToRaise;

    private void Awake()
    {
        currentMouse = Mouse.current;
    }
    public override void Execute()
    {
        base.Execute();
        InputSystem.QueueStateEvent(currentMouse, new MouseState().WithButton(mouseButtonToRaise));
        InputSystem.Update();

        // Release
        InputSystem.QueueStateEvent(currentMouse, new MouseState());
        InputSystem.Update();

    }
}
