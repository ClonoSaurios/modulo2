using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModuloExecuteBranch : Modulo
{
    [SerializeField]
    Modulo[] modulosBranch;

    [SerializeField]
    int currentModuloBranch;


    public override void Execute()
    {
        base.Execute();
        ExecuteBranch();
    }

    public void ExecuteBranch()
    {

        modulosBranch[currentModuloBranch].Execute();
    }

    public void ChangeModuloBranch(int moduloBranch)
    {
        currentModuloBranch = moduloBranch;
    }

}
