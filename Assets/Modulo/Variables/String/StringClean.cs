using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StringClean : Modulo
{
    [SerializeField]
    StringReference stringToClean;

    public override void Execute()
    {
        base.Execute();
        stringToClean.WriteStringValue("");
    }
}
