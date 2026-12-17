using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
class StringListComponentStruct
{
    [SerializeField]
    public bool useComponent;

    [SerializeField]
    public StringListComponent stringListComponent;

}

[System.Serializable]
public class StringListReference
{
    [SerializeField]
    StringListComponentStruct stringListComponentStruct;

    [SerializeField]
    List<string> stringListValue;


    public List<string> GetStringListValue()
    {
        if (stringListComponentStruct.useComponent)
        {
            return stringListComponentStruct.stringListComponent.GetStringListVariable();
        }
        else
        {
            return stringListValue;
        }

    }

    public void OverrideList(List<string> newStringList)
    {
        List<string> copiedStringList = new List<string>();

        foreach (string s in newStringList)
        {
            copiedStringList.Add(s);
        }

        if (stringListComponentStruct.useComponent)
        {
            stringListComponentStruct.stringListComponent.SetStringListVariable(copiedStringList);
        }
        else
        {
            stringListValue = copiedStringList;
        }

    }
}
