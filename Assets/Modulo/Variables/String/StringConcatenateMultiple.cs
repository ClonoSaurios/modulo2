using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StringConcatenateMultiple : Modulo
{
    [SerializeField]
    StringReference stringRef;

    [SerializeField]
    StringReference[] stringsToAdd;

    public override void Execute()
    {
        base.Execute();

        foreach (StringReference stringToAddActual in stringsToAdd)
        {
            stringRef.ConcatenateString(stringToAddActual.GetStringValue());
        }

        

    }
}
