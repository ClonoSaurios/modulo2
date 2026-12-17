using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StringListComponent : MonoBehaviour
{
    [SerializeField]
    StringListReference stringListVariable;

    [SerializeField]
    IntReference listSizeReference;

    public virtual List<string> GetStringListVariable()
    {
        return stringListVariable.GetStringListValue();
    }
    public void SetStringListVariable(List<string> newStringList)
    {
        stringListVariable.OverrideList(newStringList);
        listSizeReference.WriteIntValue(newStringList.Count);

    }

}
