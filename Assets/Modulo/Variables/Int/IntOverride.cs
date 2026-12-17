using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntOverride : Modulo
{
    [SerializeField]
    IntReference intToOverride;

    [SerializeField]
    IntReference intNew;

    public override void Execute()
    {
        base.Execute();
        intToOverride.WriteIntValue(intNew.GetIntValue());
    }
}
