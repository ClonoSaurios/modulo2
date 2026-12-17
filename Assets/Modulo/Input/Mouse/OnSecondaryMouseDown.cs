using UnityEngine;

public class OnSecondaryMouseDown : Modulo
{
    bool clicked;
    [SerializeField] Modulo[] customModulesToExecute;
    public override void Execute()
    {
        base.Execute();
        InputMouse();
    }

    void InputMouse()
    {

        if (Input.GetMouseButtonDown(1))
        {
            if (!clicked)
            {
                clicked = true;
                ExecuteModules();
            }
        }
        else
        {
            clicked = false;
        }
    }

    void ExecuteModules()
    {
        foreach (Modulo moduloCurrent in customModulesToExecute)
        {
            moduloCurrent.Execute();
        }
    }
}
