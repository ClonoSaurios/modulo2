using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StringOverride : Modulo
{
    [SerializeField]
    StringReference stringToOverride;

    [SerializeField]
    StringReference stringToWrite;

    public override void Execute()
    {
        base.Execute();
        stringToOverride.WriteStringValue(stringToWrite.GetStringValue());
    }
}
