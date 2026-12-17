using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InitObjectsRoles : Modulo
{
    [SerializeField]
    ObjectRoleSO[] objectRoles;

    public override void Execute()
    {
        base.Execute();
        InitRoles();
    }

    private void OnEnable()
    {
        InitRoles();
    }

    private void OnApplicationQuit()
    {
        foreach (ObjectRoleSO currentObjectRole in objectRoles)
        {
            currentObjectRole.ClearAllFunctions();
        }
    }

    void InitRoles()
    {
        foreach (ObjectRoleSO currentObjectRole in objectRoles)
        {
            currentObjectRole.InitFunctionsDict();
        }
    }
}
