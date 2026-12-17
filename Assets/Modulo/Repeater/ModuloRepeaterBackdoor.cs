using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModuloRepeaterBackdoor : Modulo
{
    [SerializeField]
    ModuloRepeater moduloRepeater;

    public override void Execute()
    {
        base.Execute();
        moduloRepeater.Repeat();

    }

    [ContextMenu("SetBackdoor")]
    private void SetBackdoor()
    {
        moduloRepeater.SetBackdoor(this);
    }
}
