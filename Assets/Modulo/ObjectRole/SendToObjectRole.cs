using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SendToObjectRole : Modulo
{
    [SerializeField]
    ObjectRoleSO objectRoleSO;

    [SerializeField]
    string functionID;

    public override void Execute()
    {
        objectRoleSO.ExecuteFunctionRole(functionID);
    }
}
