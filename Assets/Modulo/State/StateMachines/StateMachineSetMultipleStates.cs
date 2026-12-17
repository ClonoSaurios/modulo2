using Modular.States;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
class StateMachineSetter
{
    [SerializeField]
    StateMachine stateMachine;

    [SerializeField]
    int index;

    public void SetIndex()
    {
        stateMachine.SetCurrentState(index);
    }
}

public class StateMachineSetMultipleStates : Modulo
{

    [SerializeField]
    StateMachineSetter[] stateMachines;

    public override void Execute()
    {
        base.Execute();
        SetMultipleStates();
    }
    public void SetMultipleStates()
    {
        foreach (StateMachineSetter state in stateMachines)
        {
            state.SetIndex();
        }
    }
}
