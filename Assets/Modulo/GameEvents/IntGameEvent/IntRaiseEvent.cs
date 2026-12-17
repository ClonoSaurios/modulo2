using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntRaiseEvent : Modulo
{
    [SerializeField]
    IntEventSO intEventSO;

    [SerializeField]
    IntReference intToRaise;

    public override void Execute()
    {
        base.Execute();
        intEventSO.RaiseEvent(intToRaise.GetIntValue());
    }
}
