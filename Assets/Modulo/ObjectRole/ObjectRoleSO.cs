using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Function
{
    public string functionID;
    public Modulo moduloFunction;

    public void ExecuteFunction()
    {
        moduloFunction.Execute();
    }

}

[CreateAssetMenu(fileName = "ObjectRoleSO", menuName = "RoleSystem/ObjectRoleSO")]
public class ObjectRoleSO : ScriptableObject
{
    [SerializeField]
    List<Function> functionsList = new List<Function>();

    Dictionary<string, Function> functionsDict = new Dictionary<string, Function>();

    public void ExecuteFunctionRole(string functionID)
    {
        functionID = functionID.ToLower();

        if (functionsDict[functionID] != null)
        {
            functionsDict[functionID].ExecuteFunction();
        }
        else
        {
            Debug.Log("La función: " + functionID + " del ObjectRoleSO: " + this.name + " NO existe");
        }
        
    }

    public void InitFunctionsDict()
    {
        functionsDict.Clear();
        
        foreach(Function currentFunction in functionsList)
        {
            functionsDict.Add(currentFunction.functionID.ToLower(), currentFunction);
        }
    }

    public void SetFunction(Function currentFunction)
    {
        string functionID = currentFunction.functionID.ToLower();

        if (functionsDict.ContainsKey(functionID))
        {
            functionsDict[functionID] = currentFunction;

        }
        else
        {
            Debug.Log("La función: " + functionID + " del ObjectRoleSO: " + this.name + "NO se puede setear porque NO existe");
        }
    }

    public List<Function> GetFunctionsList()
    {
        List<Function> newFunctions = new List<Function>();

        foreach (Function currentFunction in functionsList)
        {
            newFunctions.Add(currentFunction);
        }

        return newFunctions;

    }

    public void ClearAllFunctions()

    {
        foreach(Function currentFunction in functionsList)
        {
            currentFunction.moduloFunction = null;
        }
    }
}
