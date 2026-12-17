using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEventListenerModuloEvent : GameEventListener
{

    [SerializeField]
    ModuloEvent moduloEvent;

    private void Awake()
    {
        moduloEvent.InitializeEvent();
    }

    public override void RaiseEvent()
    {
        base.RaiseEvent();
        moduloEvent.CallModuloEvent();
    }
}
