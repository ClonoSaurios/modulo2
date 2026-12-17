using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectRole : MonoBehaviour
{
    [SerializeField]
    ObjectRoleSO objectRoleSO;

    [SerializeField]
    List<Function> functionList = new List<Function>();

    private void OnEnable()
    {
        Debug.Log("Enabled ObjectRole: " + this.name);
        SetCurrentObjectRole();
        
    }

    void SetCurrentObjectRole()
    {
        foreach (Function function in functionList)
        {
            objectRoleSO.SetFunction(function);
        }
    }

    [ContextMenu("GetFunctionsFromSO")]
    private void GetFunctionsFromSO()
    {
        functionList = objectRoleSO.GetFunctionsList();
    }

}

