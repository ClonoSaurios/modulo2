using System;
using UnityEngine;

[System.Serializable]
struct BoolComponentStruct
{

    public bool useBoolComponent;
    public BoolComponent boolComponent;
}

[System.Serializable]
public class BoolReference
{
    [SerializeField]
    BoolComponentStruct boolComponentStruct;

    [SerializeField]
    bool boolValue;


    public bool GetBoolValue()
    {
        if (boolComponentStruct.useBoolComponent)
        {
            return boolComponentStruct.boolComponent.GetBoolVariable();
        }
        else
        {
            return boolValue;
        }

    }

    public void WriteBoolValue(bool newBool)
    {
        if (boolComponentStruct.useBoolComponent)
        {
            boolComponentStruct.boolComponent.SetBoolVariable(newBool);
        }
        else
        {
            boolValue = newBool;
        }

    }
}
