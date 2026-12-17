using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StringListGetItem : Modulo
{
    [SerializeField]
    StringListReference stringList;

    [SerializeField]
    StringReference stringItem;

    [SerializeField]
    IntReference index;


    public override void Execute()
    {
        base.Execute();

        string actualString = stringList.GetStringListValue()[index.GetIntValue()];
        stringItem.WriteStringValue(actualString);

    }

}
