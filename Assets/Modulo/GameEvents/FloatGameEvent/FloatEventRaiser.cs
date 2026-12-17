
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatRaiseEvent : Modulo
{
    [SerializeField]
    FloatEventSO floatEventSO;

    [SerializeField]
    FloatReference floatRef;
    public override void Execute()
    {
        base.Execute();
        RaiseEvent();
    }

    public virtual void RaiseEvent()
    {
        floatEventSO.RaiseEvent(floatRef.GetFloatValue());

    }
}
