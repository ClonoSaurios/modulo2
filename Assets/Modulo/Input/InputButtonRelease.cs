using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
class InputBindingButtonRelease
{
    [SerializeField]
    InputActionReference inputAction;

    [SerializeField]
    Modulo moduloToExecute;
    public void InitializeInput()
    {
        //onInputPerformed.InitializeEvent();
        inputAction.action.Enable(); //Primero: Activamos el InputAction porque por default está desactivado

        inputAction.action.canceled += ExecuteInput;

        inputAction.action.canceled += PrintCustom;
    }

    public void DisableInput()
    {
        inputAction.action.Disable(); //Primero: Activamos el InputAction porque por default está desactivado

        inputAction.action.canceled -= ExecuteInput;

    }

    void ExecuteInput(InputAction.CallbackContext ctx)
    {
        moduloToExecute.Execute();
        //onInputPerformed.CallModuloEvent();
    }

    void PrintCustom(InputAction.CallbackContext ctx)
    {
        Debug.Log("RELEASED: " + inputAction.name);
    }
}

public class InputButtonRelease : MonoBehaviour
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
