using System;
using UnityEngine;

[System.Serializable]
struct StringComponentStruct
{

    public bool useComponent;
    public StringComponent stringComponent;
}

[System.Serializable]
public class StringReference
{
    [SerializeField]
    StringComponentStruct stringComponentStruct;

    [SerializeField]
    string stringValue;


    public string GetStringValue()
    {
        if (stringComponentStruct.useComponent)
        {
            return stringComponentStruct.stringComponent.GetStringVariable();
        }
        else
        {
            return stringValue;
        }
       
    }

    public void WriteStringValue(string newString)
    {
        if (stringComponentStruct.useComponent)
        {
            stringComponentStruct.stringComponent.SetStringVariable(newString);
        }
        else
        {
            stringValue = newString;
        }

    }

    public void ConcatenateString(string stringToConcatenate)
    {
        if (stringComponentStruct.useComponent)
        {
            stringComponentStruct.stringComponent.SetStringVariable(stringComponentStruct.stringComponent.GetStringVariable() + stringToConcatenate);
        }
        else
        {
            stringValue = stringValue += stringToConcatenate;
        }

            
    }
}
