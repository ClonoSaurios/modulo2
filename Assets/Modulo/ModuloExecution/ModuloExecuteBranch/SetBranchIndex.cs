using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetBranchIndex : Modulo
{
    [SerializeField]
    ModuloExecuteBranch branch;

    [SerializeField]
    IntReference index;

    public override void Execute()
    {
        base.Execute();
        branch.ChangeModuloBranch(index.GetIntValue());
    }
}
