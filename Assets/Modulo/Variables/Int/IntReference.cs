using System;
using UnityEngine;

[System.Serializable]
struct IntComponentStruct
{

    public bool useComponent;
    public IntComponent intComponent;
}

[System.Serializable]
public class IntReference
{
    [SerializeField]
    IntComponentStruct intComponentStruct;

    [SerializeField]
    int intValue;


    public int GetIntValue()
    {
        if (intComponentStruct.useComponent)
        {
            return intComponentStruct.intComponent.GetIntVariable();
        }
        else
        {
            return intValue;
        }
    }

    public void WriteIntValue(int newInt)
    {
        if (intComponentStruct.useComponent)
        {
            intComponentStruct.intComponent.AssignInt(newInt);
        }
        else
        {
            intValue = newInt;
        }
    }
}
