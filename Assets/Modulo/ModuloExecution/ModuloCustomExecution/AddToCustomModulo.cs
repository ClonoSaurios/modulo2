using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddToCustomModulo : Modulo
{
    [SerializeField]
    ExecuteCustom executeCustom;

    [SerializeField]
    Modulo customModuloToAdd;
    public override void Execute()
    {
        base.Execute();
        executeCustom.SetCustomModulo(customModuloToAdd);
    }
}
