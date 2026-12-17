using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Modular.States;

public class StateAppendMonoToState : Modulo
{
    [SerializeField]
    bool appendInAwake = true;

    [SerializeField]
    State[] states;

    [SerializeField]
    MonoBehaviour[] monos;

    private void Awake()
    {
        if (appendInAwake)
        {
            Execute();
        }

    }

    public override void Execute()
    {
        base.Execute();
        AppendMonos();
    }

    void AppendMonos()
    {
        foreach (State actualState in  states)
        {
            foreach (MonoBehaviour monoActual in monos)
            {
                actualState.AppendMonoBehaviour(monoActual);
            }
        }
    }
}
