using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModuloRepeater : Modulo
{
    [SerializeField]
    Modulo moduloToRepeat;

    [SerializeField]
    IntReference timesToRepeat;

    [SerializeField]
    IntReference iRef;

    [SerializeField]
    ModuloEvent onFinished;

    [SerializeField]
    ModuloRepeaterBackdoor backDoor;

    private void Awake()
    {
        onFinished.InitializeEvent();
    }

    public override void Execute()
    {
        base.Execute();
        Repeat();
    }

    public void Repeat()
    {
        int times = timesToRepeat.GetIntValue();
        int i = iRef.GetIntValue();

        if (i < times)
        {
            i++;
            iRef.WriteIntValue(i);
            moduloToRepeat.Execute();
        }
        else
        {
            iRef.WriteIntValue(0);
            onFinished.CallModuloEvent();
        }
    }

    public void SetBackdoor(ModuloRepeaterBackdoor actualBackdoor)
    {
        backDoor = actualBackdoor;
    }
}
