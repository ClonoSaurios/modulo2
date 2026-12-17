using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExecuteModuloOnce : Modulo
{
    [SerializeField]
    bool executed;

    [SerializeField]
    Modulo moduloToExecute;

    public override void Execute()
    {
        base.Execute();

        if (!executed)
        {
            moduloToExecute.Execute();
            executed = true;
        }
    }

    public void ResetExecution()
    {
        executed = false;
    }
}
