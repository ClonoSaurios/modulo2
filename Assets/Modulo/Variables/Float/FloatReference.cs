using System;
using UnityEngine;

[System.Serializable]
struct ComponentStruct {

    public bool useFloatComponent;
    public FloatComponent floatComponent;
}

[System.Serializable]
public class FloatReference
{
    [SerializeField]
    ComponentStruct floatComponentStruct;

    [SerializeField]
    float floatValue;


    public float GetFloatValue()
    {
        if (floatComponentStruct.useFloatComponent)
        {
            return floatComponentStruct.floatComponent.GetFloatVariable();
        }
        else
        {
            return floatValue;
        }
       
    }

    public void WriteFloatValue(float newFloat)
    {
        if (floatComponentStruct.useFloatComponent)
        {
            floatComponentStruct.floatComponent.SetFloatVariable(newFloat);
        }
        else
        {
            floatValue = newFloat;
        }

    }
}
