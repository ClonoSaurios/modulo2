using UnityEngine;
using Modular.States;

public class StateSetStateMachineIndex : Modulo
{
    [SerializeField]
    StateMachine stateMachine;

    [SerializeField]
    IntReference index;
    public override void Execute()
    {
        base.Execute();
        stateMachine.SetCurrentState(index.GetIntValue());
    }
}
