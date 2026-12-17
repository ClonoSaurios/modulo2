using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExecuteCustom : Modulo
{
    [SerializeField]
    Modulo customModulo;
    public override void Execute()
    {
        base.Execute();

        if (customModulo != null )
        {
            customModulo.Execute();
            EmptyCustomModulo();

        }
    }

    public void SetCustomModulo(Modulo newCustomModulo)
    {
        customModulo = newCustomModulo;
    }

    void EmptyCustomModulo()
    {
        customModulo = null;
    }
}
