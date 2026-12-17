using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
class InputBindingButton
{
    [SerializeField]
    InputActionReference inputAction;

    [SerializeField]
    Modulo moduloToExecute;
    public void InitializeInput()
    {
        //onInputPerformed.InitializeEvent();
        inputAction.action.Enable(); //Primero: Activamos el InputAction porque por default está desactivado

        inputAction.action.performed += ExecuteInput;
    }

    public void DisableInput()
    {
        inputAction.action.Disable(); //Primero: Activamos el InputAction porque por default está desactivado

        inputAction.action.performed -= ExecuteInput;
    }

    void ExecuteInput(InputAction.CallbackContext ctx)
    {
        moduloToExecute.Execute();
        //onInputPerformed.CallModuloEvent();
    }

}

public class InputButtonPress : MonoBehaviour
{
    [SerializeField]
    InputBindingButton[] inputsList;

    public void InitiateAllFetchedInputs()
    {
        foreach (InputBindingButton actualInputBindingButton in inputsList)
        {
            actualInputBindingButton.InitializeInput();
        }
    }

    void DisableAllFetchedInputs()
    {
        foreach (InputBindingButton actualInputBindingButton in inputsList)
        {
            actualInputBindingButton.DisableInput();
        }
    }

    private void OnEnable()
    {
        InitiateAllFetchedInputs();
    }

    private void OnDisable()
    {
        DisableAllFetchedInputs();
    }

}
