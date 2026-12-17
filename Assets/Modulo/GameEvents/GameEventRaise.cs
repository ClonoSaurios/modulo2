using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEventRaise : Modulo
{
    [SerializeField]
    GameEventSO gameEventSO;

    public override void Execute()
    {
        base.Execute();
        gameEventSO.RaiseEvent();
    }
}
