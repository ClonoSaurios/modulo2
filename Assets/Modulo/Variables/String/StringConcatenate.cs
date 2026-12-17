using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StringConcatenate : Modulo
{
    [SerializeField]
    StringReference stringRef;

    [SerializeField]
    StringReference stringToAdd;

    public override void Execute()
    {
        base.Execute();
        stringRef.ConcatenateString(stringToAdd.GetStringValue());

    }
}
